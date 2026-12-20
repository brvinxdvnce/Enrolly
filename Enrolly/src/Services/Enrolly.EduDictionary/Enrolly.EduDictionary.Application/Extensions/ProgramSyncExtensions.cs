using DictionaryWorker.DTOs;
using Enrolly.Contracts.Events.Events.Dictionary.ProgramEvents;
using Enrolly.EduDictionary.Application.Services.Implementations;
using Enrolly.EduDictionary.Domain.Enums;
using Enrolly.EduDictoinary.Domain.Entities;
using Enrolly.Shared.Logging;

namespace Enrolly.EduDictionary.Application.Extensions;

public static class ProgramSyncExtensions
{
    public static bool SyncFrom(this Program entity, ProgramDto dto)
    {
        var remoteFacultyId = dto.Faculty?.Id ?? Guid.Empty;
        var remoteEduId = dto.EducationLevel?.Id ?? 0;
        var createdAt = dto.CreateTime.ToUtc();

        var changed = entity.Name != dto.Name
                      || entity.Code != dto.Code
                      || entity.Language != dto.Language
                      || entity.EducationForm != dto.EducationForm
                      || !DateChecker.IsSame(entity.CreatedAt, createdAt)
                      || entity.FacultyId != remoteFacultyId
                      || entity.EducationLevelId != remoteEduId
                      || entity.RelevanceStatus != RelevanceStatus.Active;

        if (!changed) return false;

        entity.Name = dto.Name;
        entity.Code = dto.Code;
        entity.Language = dto.Language;
        entity.EducationForm = dto.EducationForm;
        entity.CreatedAt = createdAt;
        entity.FacultyId = remoteFacultyId;
        entity.EducationLevelId = remoteEduId;
        entity.RelevanceStatus = RelevanceStatus.Active;

        entity.AddEvent(new ProgramUpdatedEvent(
            entity.Id,
            entity.ImportedAt,
            entity.Name,
            entity.Code,
            entity.Language,
            entity.EducationForm,
            dto.Faculty?.Id,
            dto.EducationLevel?.Id));
        return true;
    }

    public static Program ToDomainEntity(this ProgramDto dto)
    {
        var entity = new Program(
            dto.Id,
            dto.Name,
            dto.Code,
            dto.Language,
            dto.EducationForm,
            dto.CreateTime.ToUtc(),
            dto.Faculty?.Id ?? Guid.Empty,
            dto.EducationLevel?.Id ?? 0,
            RelevanceStatus.Active);

        entity.AddEvent(new ProgramImportedEvent(
            entity.Id,
            entity.ImportedAt,
            entity.Name,
            entity.Code,
            entity.Language,
            entity.EducationForm,
            dto.Faculty?.Id,
            dto.EducationLevel?.Id));

        return entity;
    }
}