using CSharpFunctionalExtensions;
using Enrolly.Admissions.Domain.Enums;
using Enrolly.Contracts.Events.Abstractions;
using Enrolly.Contracts.Events.Events.Admissions;
using Enrolly.Shared.Logging.Utils.Result;

namespace Enrolly.Admissions.Domain.Entities;

public class Admission : DomainEntity
{
    public Admission () {}

    public Admission(Guid applicantId)
    {
        Id = Guid.NewGuid();
        ApplicantId = applicantId;
        AdmissionStatus = AdmissionStatus.Created;
        LastUpdateTime = DateTime.UtcNow;
    }
    
    public Guid Id { get; private set; }
    public Guid ApplicantId { get; set; }
    public Guid? ManagerId { get; set; }
    public AdmissionStatus AdmissionStatus { get; set; }
    public List<AdmissionProgram> Programs { get; set; } = new List<AdmissionProgram>();
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
    public DateTime LastUpdateTime { get; set; }
    
    public Applicant? Applicant { get; set; }
    
    public Result AssignManager(Guid managerId, Applicant applicant, Manager manager)
    {
        if (ManagerId is not null)
            return Result.Failure(ResultResponse.Conflict("Admission already has a manager"));

        ManagerId = managerId;
        
        LastUpdateTime = DateTime.UtcNow;
        
        AddEvent(new ManagerAssignedToAdmissionEvent(
            ApplicantId,
            managerId,
            Id,
            applicant.Email,
            manager.Email,
            applicant.Name,
            manager.Name));

        return Result.Success();
    }
    
    public Result DismissManager(Applicant applicant, Manager manager)
    {
        if (ManagerId is null)
            return Result.Failure(
                ResultResponse.Conflict("Admission has no manager assigned"));

        if (ManagerId != manager.Id)
            return Result.Failure(
                ResultResponse.Conflict("Manager does not match the assigned manager"));

        ManagerId = null;
        
        LastUpdateTime = DateTime.UtcNow;
        
        AddEvent(new ManagerRemovedFromAdmissionEvent(
            ApplicantId,
            manager.Id,
            Id,
            applicant.Email,
            manager.Email,
            applicant.Name,
            manager.Name));

        return Result.Success();
    }
}