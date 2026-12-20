using DictionaryWorker.DTOs;
using Enrolly.Contracts.Events.Events.Dictionary.EducationLevelEvents;
using Enrolly.EduDictionary.Domain.Entities;
using Enrolly.EduDictionary.Domain.Enums;

namespace Enrolly.EduDictionary.Application.Extensions;

public static class EducationLevelSyncExtensions
{
    public static bool SyncFrom(this EducationLevel entity, EducationLevelDto dto)
    {
        if (entity.Name == dto.Name && entity.RelevanceStatus == RelevanceStatus.Active)
            return false;

        entity.Name = dto.Name;
        entity.RelevanceStatus = RelevanceStatus.Active;
        entity.AddEvent(new EducationLevelUpdatedEvent(entity.Id, entity.Name));
        return true;
    }

    public static EducationLevel ToDomainEntity(this EducationLevelDto dto)
    {
        var entity = new EducationLevel(dto.Id, dto.Name, RelevanceStatus.Active);
        entity.AddEvent(new EducationLevelImportedEvent(dto.Id, dto.Name));
        return entity;
    }
}