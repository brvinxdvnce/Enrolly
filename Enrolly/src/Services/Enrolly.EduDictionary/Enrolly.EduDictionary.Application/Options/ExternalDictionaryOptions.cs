using System.ComponentModel.DataAnnotations;

namespace Enrolly.EduDictionary.Application.Options;

public sealed class ExternalDictionaryOptions
{
    public const string SectionName = "ExternalDictionary";

    public const string HttpClientName = "1c-mockup.kreosoft.client";

    [Required]
    public Uri BaseAddress { get; set; } = null!;

    [Required]
    public EndpointsOptions Endpoints { get; set; } = new();

    [Required]
    public ProgramsPaginationOptions ProgramsPagination { get; set; } = new();
    
    public sealed class EndpointsOptions
    {
        [Required] public string EducationLevels { get; set; } = string.Empty;
        [Required] public string DocumentTypes   { get; set; } = string.Empty;
        [Required] public string Faculties       { get; set; } = string.Empty;
        [Required] public string Programs        { get; set; } = string.Empty;
    }
    
    public sealed class ProgramsPaginationOptions
    {
        [Range(1, int.MaxValue)] public int InitialPage { get; set; } = 1;
        [Range(1, 1000)]         public int PageSize    { get; set; } = 10;
    }
}