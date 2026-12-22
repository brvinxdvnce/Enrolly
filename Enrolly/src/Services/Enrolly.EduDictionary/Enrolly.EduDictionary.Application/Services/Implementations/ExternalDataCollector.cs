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
    
    public async Task ImportAll(CancellationToken ct = default)
    {
        _logger.LogInformation("Import all");
        
        await ImportEducationLevels(ct);
        await ImportDocumentTypes(ct);
        await ImportFaculties(ct);
        await ImportPrograms(ct);
        
        _logger.LogInformation("Import of all dictionaries finished");
    }

    private async Task ImportDataOn<TDictionary>(
        Func<DictionaryDbContext, HttpClient, CancellationToken, Task<SyncStats>> update,
        CancellationToken ct = default) where TDictionary : class
    {
        try
        {
            _logger.LogInformation("Importing of dictionary '{Dictionary}' has begun", typeof(TDictionary).Name);
            
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
            var httpClient = CreateHttpClient();

            var summary = ImportSummary.StartImport<TDictionary>();
            summary.AddStats(await update(dbContext, httpClient, ct));
            summary.StopImport();
            
            await dbContext.Imports.AddAsync(summary, ct);
            
            await dbContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during importing {Dictionary}", typeof(TDictionary).Name);
        }
    }

    public async Task ImportEducationLevels(CancellationToken ct = default) =>
        await ImportDataOn<EducationLevel>(UpdateEducationLevels, ct);
    
    public async Task ImportDocumentTypes(CancellationToken ct = default) =>
        await ImportDataOn<DocumentType>(UpdateDocumentTypes, ct);
    
    public async Task ImportFaculties(CancellationToken ct = default) =>
        await ImportDataOn<Faculty>(UpdateFaculties, ct);
    
    public async Task ImportPrograms(CancellationToken ct = default) =>
        await ImportDataOn<Program>(UpdatePrograms, ct);

    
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