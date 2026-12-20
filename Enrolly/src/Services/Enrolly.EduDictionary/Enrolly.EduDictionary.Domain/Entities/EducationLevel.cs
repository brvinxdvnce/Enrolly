
using Enrolly.Contracts.Events.Abstractions;
using Enrolly.Contracts.Events.Events.Dictionary.EducationLevelEvents;
using Enrolly.EduDictionary.Domain.Enums;

namespace Enrolly.EduDictionary.Domain.Entities;

public class EducationLevel : DomainEntity
{
    public EducationLevel () {}
    
    public EducationLevel(int id, string name, RelevanceStatus status = RelevanceStatus.Active)
    {
        Id = id;
        Name = name;
        ImportedAt = DateTime.UtcNow;
        RelevanceStatus = status;
    }

    public int Id  { get; set; }
    public string Name { get; set; } = "";
    public DateTime ImportedAt { get; set; }
    public RelevanceStatus RelevanceStatus { get; set; }
    
    public void MarkDeleted()
    {
        RelevanceStatus = RelevanceStatus.Deleted;
        AddEvent(new EducationLevelDeletedEvent(Id));
    }
}
