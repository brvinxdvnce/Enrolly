using Enrolly.Admissions.Domain.Enums;
using Enrolly.Shared.Logging.Utils.Enums;

namespace Enrolly.Admissions.Domain.Repositories.Contracts;

public sealed record AdmissionsQuery(
    string? ApplicantName,
    string? Program,
    string? Faculty,
    AdmissionStatus? Status,
    bool? IsManaged,
    Guid? ManagerId,
    OrderDirection? LastUpdateSortDirection,
    int Page,
    int PageSize);