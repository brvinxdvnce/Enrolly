using DictionaryWorker.DTOs;
using Enrolly.Contracts.Events.Events.Dictionary.FacultyEvents;
using Enrolly.EduDictionary.Application.Services.Implementations;
using Enrolly.EduDictionary.Domain.Enums;
using Enrolly.EduDictoinary.Domain.Entities;
using Enrolly.Shared.Logging;

namespace Enrolly.EduDictionary.Application.Extensions;

public static class FacultySyncExtensions
{
    public static bool SyncFrom(this Faculty entity, FacultyDto dto)
    {
        var createdAt = dto.CreateTime.ToUtc();

        var changed = entity.Name != dto.Name
                      || !DateChecker.IsSame(entity.CreatedAt, createdAt)
                      || entity.RelevanceStatus != RelevanceStatus.Active;

        if (!changed) return false;

        entity.Name = dto.Name;
        entity.CreatedAt = createdAt;
        entity.RelevanceStatus = RelevanceStatus.Active;
        entity.AddEvent(new FacultyUpdatedEvent(entity.Id, entity.Name, entity.ImportedAt));
        return true;
    }

    public static Faculty ToEntity(this FacultyDto dto)
    {
        var entity = new Faculty(dto.Id, dto.Name, dto.CreateTime.ToUtc(), RelevanceStatus.Active);
        entity.AddEvent(new FacultyImportedEvent(entity.Id, entity.Name, entity.ImportedAt));
        return entity;
    }
}