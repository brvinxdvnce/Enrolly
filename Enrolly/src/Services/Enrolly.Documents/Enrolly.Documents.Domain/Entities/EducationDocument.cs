using System.Reflection.Metadata;
using Enrolly.Contracts.Events.Abstractions;
using Enrolly.Documents.Domain.ValueObjects;

namespace Enrolly.Documents.Domain.Entities;

public class EducationDocument : DomainEntity
{
    public EducationDocument () {}
    
    public Guid Id { get; set; } = Guid.NewGuid();
    public DocumentNumber Number { get; set; }
    public DateOnly IssueDate { get; set; }
    public string IssuedBy { get; set; }
    public Qualification Qualification { get; set; }
    public Speciality Speciality { get; set; }
    public AverageGrade AverageGrade { get; set; }
    public Guid ApplicantId { get; set; }
    public Guid DocumentTypeId { get; set; }
    
    public EducationDocumentType DocumentType { get; set; }
    public ICollection<File> Files { get; set; }
    public Applicant Applicant { get; set; }
}