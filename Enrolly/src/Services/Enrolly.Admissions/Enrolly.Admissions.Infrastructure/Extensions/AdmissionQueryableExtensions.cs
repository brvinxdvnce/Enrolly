using Enrolly.Admissions.Domain.Entities;
using Enrolly.Admissions.Domain.Repositories.Contracts;
using Enrolly.Shared.Logging.Utils.Enums;

namespace Enrolly.Admissions.Infrastructure.Extensions;

internal static class AdmissionQueryableExtensions
{
    public static IQueryable<Admission> ApplyFilters(this IQueryable<Admission> admissions, AdmissionsQuery query)
        => Filters.Aggregate(
            admissions, 
            (current, filter) => 
                filter(current, query));
    
    public static IQueryable<Admission> ApplySorting(this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.LastUpdateSortDirection is null
            ? admissions
            : query.LastUpdateSortDirection == OrderDirection.Ascending
                ? admissions.OrderBy(a => a.LastUpdateTime)
                : admissions.OrderByDescending(a => a.LastUpdateTime);

    private static readonly Func<IQueryable<Admission>, AdmissionsQuery, IQueryable<Admission>>[] Filters =
    {
        (q, query) => q.FilterByApplicantName(query),
        (q, query) => q.FilterByProgram(query),
        (q, query) => q.FilterByFaculty(query),
        (q, query) => q.FilterByAdmissionStatus(query),
        (q, query) => q.FilterByIsManaged(query),
        (q, query) => q.FilterByManagerId(query),
    };

    private static IQueryable<Admission> FilterByApplicantName(
        this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.ApplicantName is null
            ? admissions
            : admissions.Where(a => a.Applicant!.Name.Contains(query.ApplicantName));

    private static IQueryable<Admission> FilterByProgram(
        this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.Program is null
            ? admissions
            : admissions.Where(a => a.Programs.Any(p => p.Program.Name.Contains(query.Program)));

    private static IQueryable<Admission> FilterByFaculty(
        this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.Faculty is null
            ? admissions
            : admissions.Where(a => a.Programs.Any(p => p.Program.Faculty.Name.Contains(query.Faculty)));

    private static IQueryable<Admission> FilterByAdmissionStatus(
        this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.Status is null
            ? admissions
            : admissions.Where(a => a.AdmissionStatus == query.Status);

    private static IQueryable<Admission> FilterByIsManaged(
        this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.IsManaged is null
            ? admissions
            : admissions.Where(a => a.ManagerId != null);

    private static IQueryable<Admission> FilterByManagerId(
        this IQueryable<Admission> admissions, AdmissionsQuery query)
        => query.ManagerId is null
            ? admissions
            : admissions.Where(a => a.ManagerId == query.ManagerId);

}