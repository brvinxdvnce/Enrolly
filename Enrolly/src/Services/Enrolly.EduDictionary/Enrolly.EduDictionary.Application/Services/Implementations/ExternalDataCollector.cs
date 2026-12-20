using System.Net.Http.Json;
using DictionaryWorker.DTOs;
using Enrolly.EduDictionary.Application.Database;
using Enrolly.EduDictionary.Application.Models;
using Enrolly.EduDictionary.Application.Options;
using Enrolly.EduDictionary.Application.Services.Interfaces;
using Enrolly.EduDictionary.Domain.DTOs;
using Enrolly.EduDictionary.Domain.Entities;
using Enrolly.EduDictoinary.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Enrolly.EduDictionary.Application.Extensions;

namespace Enrolly.EduDictionary.Application.Services.Implementations;

public class ExternalDataCollector : IExternalDataCollector
{
    private readonly ILogger<ExternalDataCollector> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ExternalDictionaryOptions _externalDictionaryOptions;
    
    public ExternalDataCollector(
        IServiceScopeFactory scopeFactory,
        ILogger<ExternalDataCollector> logger,
        IHttpClientFactory httpClientFactory,
        IOptions<ExternalDictionaryOptions> externalDictionaryOptions)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _externalDictionaryOptions = externalDictionaryOptions.Value;
        _scopeFactory = scopeFactory;
    }
    
    public async Task ImportAll(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
            var httpClient = CreateHttpClient();

            var eduLevelSummary = ImportSummary.StartImport<EducationLevel>();
            var res1 = await UpdateEducationLevels(dbContext, httpClient, cancellationToken);
            eduLevelSummary.AddStats(res1);
            eduLevelSummary.StopImport();
                
            var docTypeSummary = ImportSummary.StartImport<DocumentType>();
            var res2 = await UpdateDocumentTypes(dbContext, httpClient, cancellationToken);
            docTypeSummary.AddStats(res2);
            docTypeSummary.StopImport();
                
            var facultySummary = ImportSummary.StartImport<Faculty>();
            var res3 = await UpdateFaculties(dbContext, httpClient, cancellationToken);
            facultySummary.AddStats(res3);
            facultySummary.StopImport();
                
            var programSummary = ImportSummary.StartImport<Program>();
            var res4 = await UpdatePrograms(dbContext, httpClient, cancellationToken);
            programSummary.AddStats(res4);
            programSummary.StopImport();
            
            await dbContext.Imports.AddAsync(eduLevelSummary, cancellationToken);
            await dbContext.Imports.AddAsync(docTypeSummary, cancellationToken);
            await dbContext.Imports.AddAsync(facultySummary, cancellationToken);
            await dbContext.Imports.AddAsync(programSummary, cancellationToken);
            
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured during importing");
        }
    }

    public async Task ImportEducationLevels(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
            var httpClient = CreateHttpClient();

            var eduLevelSummary = ImportSummary.StartImport<EducationLevel>();
            var res1 = await UpdateEducationLevels(dbContext, httpClient, cancellationToken);
            eduLevelSummary.AddStats(res1);
            eduLevelSummary.StopImport();
            
            await dbContext.Imports.AddAsync(eduLevelSummary, cancellationToken);
            
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured during importing");
        }
    }
    
    public async Task ImportDocumentTypes(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
            var httpClient = CreateHttpClient();

            var docTypeSummary = ImportSummary.StartImport<DocumentType>();
            var res2 = await UpdateDocumentTypes(dbContext, httpClient, cancellationToken);
            docTypeSummary.AddStats(res2);
            docTypeSummary.StopImport();
            
            await dbContext.Imports.AddAsync(docTypeSummary, cancellationToken);
            
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured during importing");
        }
    }
    
    public async Task ImportFaculties(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
            var httpClient = CreateHttpClient();

            var facultySummary = ImportSummary.StartImport<Faculty>();
            var res3 = await UpdateFaculties(dbContext, httpClient, cancellationToken);
            facultySummary.AddStats(res3);
            facultySummary.StopImport();

            await dbContext.Imports.AddAsync(facultySummary, cancellationToken);
            
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured during importing");
        }
    }
    
    public async Task ImportPrograms(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
            var httpClient = CreateHttpClient();

            var programSummary = ImportSummary.StartImport<Program>();
            var res4 = await UpdatePrograms(dbContext, httpClient, cancellationToken);
            programSummary.AddStats(res4);
            programSummary.StopImport();

            await dbContext.Imports.AddAsync(programSummary, cancellationToken);
            
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured during importing");
        }
    }
    
    private async Task<SyncStats> UpdateEducationLevels(
        DictionaryDbContext dbContext,
        HttpClient httpClient, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Import of education levels has begun");
        
        var remoteData = await httpClient.GetFromJsonAsync<List<EducationLevelDto>>(
            _externalDictionaryOptions.Endpoints.EducationLevels,
            cancellationToken);

        if (remoteData == null) return new SyncStats();
        
        var localData = await dbContext.EducationLevels.ToListAsync(cancellationToken);

        var syncStats = new SyncStats { Received = remoteData.Count };
        
        var localMap = localData.ToDictionary(x => x.Id);

        foreach (var dto in remoteData)
        {
            if (localMap.TryGetValue(dto.Id, out var local))
            {
                if (local.SyncFrom(dto)) syncStats.CountUpdated();
                localMap.Remove(dto.Id);
            }
            else
            {
                await dbContext.EducationLevels.AddAsync(
                    dto.ToDomainEntity(),
                    cancellationToken);
                
                syncStats.CountAdded();
            }
        }

        foreach (var item in localMap.Values)
        {
            item.MarkDeleted();
            syncStats.CountDeleted();
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation(
            "Import of education levels has ended. {stats}", syncStats);
        
        return syncStats;
    }

    private async Task<SyncStats> UpdateDocumentTypes(
        DictionaryDbContext dbContext,
        HttpClient httpClient, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Import of document types has begun");
        
        var remoteData = await httpClient.GetFromJsonAsync<List<DocumentTypeDto>>(
            _externalDictionaryOptions.Endpoints.DocumentTypes,
            cancellationToken);
        
        if (remoteData == null) return new SyncStats();

        var localDocTypes = 
            await dbContext.DocumentTypes
                .Include(d => d.NextEducationLevels)
                .ToListAsync(cancellationToken);
       
        var syncStats = new SyncStats(remoteData.Count);
        
        var localDocTypesMap = localDocTypes.ToDictionary(x => x.Id);
        
        var eduLevelsMap = await dbContext.EducationLevels.ToDictionaryAsync(e => e.Id, cancellationToken);
        
        foreach (var dto in remoteData)
        {
            if (localDocTypesMap.TryGetValue(dto.Id, out var local))
            {
                if (local.SyncFrom(dto, eduLevelsMap)) syncStats.CountUpdated();
                localDocTypesMap.Remove(dto.Id);
            }
            else
            {
                await dbContext.DocumentTypes.AddAsync(dto.ToEntity(eduLevelsMap), cancellationToken);
                syncStats.CountAdded();
            }
        }

        foreach (var item in localDocTypesMap.Values)
        {
            item.MarkDeleted();
            syncStats.CountDeleted();
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Import of document types has ended. {Stats}", syncStats);
        
        return syncStats;
    }

    private async Task<SyncStats> UpdateFaculties(
        DictionaryDbContext dbContext, 
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Import of faculties has begun.");
        
        var remoteData = await httpClient.GetFromJsonAsync<List<FacultyDto>>(
            _externalDictionaryOptions.Endpoints.Faculties,
            cancellationToken);

        if (remoteData == null) return new SyncStats();

        var localData = await dbContext.Faculties.ToListAsync(cancellationToken);
        
        var syncStats = new SyncStats(remoteData.Count);

        var localMap = localData.ToDictionary(x => x.Id);

        foreach (var dto in remoteData)
        {
            if (localMap.TryGetValue(dto.Id, out var local))
            {
                if (local.SyncFrom(dto)) syncStats.CountUpdated();
                localMap.Remove(dto.Id);
            }
            else
            {
                await dbContext.Faculties.AddAsync(dto.ToEntity(), cancellationToken);
                syncStats.CountAdded();
            }
        }

        foreach (var item in localMap.Values)
        {
            item.MarkDeleted();
            syncStats.CountDeleted();
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Import of faculties has ended. {Stats}", syncStats);

        return syncStats;
    }

    private async Task<SyncStats> UpdatePrograms(
        DictionaryDbContext dbContext,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Import of programs has begun.");
        
        var syncStats = new SyncStats();
        
        var localData = await dbContext.Programs
            .Include(p => p.Faculty)
            .Include(p => p.EducationLevel)
            .ToListAsync(cancellationToken);
        
        var localMap = localData.ToDictionary(x => x.Id);

        int page = _externalDictionaryOptions.ProgramsPagination.InitialPage;
        int size = _externalDictionaryOptions.ProgramsPagination.PageSize;
        
        while (true)
        {
            var remoteRawData = await httpClient.GetFromJsonAsync<KreoProgramResponseDto>(
                $"{_externalDictionaryOptions.Endpoints.Programs}?page={page}&size={size}",
                cancellationToken);

            if (remoteRawData is null || remoteRawData?.Programs is null) break;
            
            var remoteData = remoteRawData?.Programs.ToList();
            
            syncStats.AddReceived(remoteData.Count);
            
            foreach (var dto in remoteData)
            {
                if (localMap.TryGetValue(dto.Id, out var local))
                {
                    if (local.SyncFrom(dto)) syncStats.CountUpdated();
                    localMap.Remove(dto.Id);
                }
                else
                {
                    await dbContext.Programs.AddAsync(dto.ToDomainEntity(), cancellationToken);
                    syncStats.CountAdded();
                }
            }
            
            page += 1;
            
            if (remoteData.Count < size) break;
        }
        
        foreach (var item in localMap.Values)
        {
            item.MarkDeleted();
            syncStats.CountDeleted();
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Import of programs has ended. {Stats}", syncStats);

        return syncStats;
    }
    
    private HttpClient CreateHttpClient() => _httpClientFactory.CreateClient(ExternalDictionaryOptions.HttpClientName);
}