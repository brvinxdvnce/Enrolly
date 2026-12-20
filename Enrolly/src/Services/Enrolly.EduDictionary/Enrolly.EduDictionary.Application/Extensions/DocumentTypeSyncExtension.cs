using Enrolly.Contracts.Events.Events.Dictionary.DocumentTypeEvents;
using Enrolly.EduDictionary.Application.Services.Implementations;
using Enrolly.EduDictionary.Domain.DTOs;
using Enrolly.EduDictionary.Domain.Entities;
using Enrolly.EduDictionary.Domain.Enums;
using Enrolly.Shared.Logging;

namespace Enrolly.EduDictionary.Application.Extensions;

public static class DocumentTypeSyncExtension
{
    public static bool SyncFrom(
        this DocumentType entity,
        DocumentTypeDto dto,
        IReadOnlyDictionary<int, EducationLevel> eduLevelsMap)
    {
        var remoteEduId = dto.EducationLevel?.Id ?? 0;
        var createdAt = dto.CreateTime.ToUtc();

        var newNextIds = dto.NextEducationLevels?
                             .Select(n => n.Id)
                             .OrderBy(id => id)
                             .ToList() ?? new List<int>();
        
        var currentNextIds = entity.NextEducationLevels
            .Select(n => n.Id)
            .OrderBy(id => id)
            .ToList();

        var changed = entity.RelevanceStatus != RelevanceStatus.Active
                      || entity.Name != dto.Name
                      || !DateChecker.IsSame(entity.CreatedAt, createdAt)
                      || entity.EducationLevelId != remoteEduId
                      || !currentNextIds.SequenceEqual(newNextIds);

        if (!changed) return false;

        entity.Name = dto.Name;
        entity.CreatedAt = createdAt;
        entity.EducationLevelId = remoteEduId;
        entity.RelevanceStatus = RelevanceStatus.Active;

        entity.NextEducationLevels.Clear();
        foreach (var id in newNextIds)
            if (eduLevelsMap.TryGetValue(id, out var edu))
                entity.NextEducationLevels.Add(edu);

        entity.AddEvent(new DocumentTypeUpdatedEvent(
            entity.Id,
            entity.ImportedAt,
            entity.Name,
            entity.EducationLevelId,
            entity.NextEducationLevels.Select(el => el.Id).ToArray()));
        return true;
    }

    public static DocumentType ToEntity(
        this DocumentTypeDto dto,
        IReadOnlyDictionary<int, EducationLevel> eduLevelsMap)
    {
        var entity = new DocumentType(
            dto.Id,
            dto.Name,
            dto.CreateTime.ToUtc(),
            dto.EducationLevel?.Id ?? 0,
            RelevanceStatus.Active);

        foreach (var id in dto.NextEducationLevels?.Select(e => e.Id) ?? Enumerable.Empty<int>())
            if (eduLevelsMap.TryGetValue(id, out var edu))
                entity.NextEducationLevels.Add(edu);

        entity.AddEvent(new DocumentTypeImportedEvent(
            entity.Id,
            entity.ImportedAt,
            dto.Name,
            dto.EducationLevel?.Id ?? 0,
            dto.NextEducationLevels?.Select(i => i.Id).ToArray() ?? Array.Empty<int>()));

        return entity;
    }
}