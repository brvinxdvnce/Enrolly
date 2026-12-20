using Enrolly.EduDictionary.Application.Models;
using Enrolly.EduDictionary.Domain.Entities;

namespace Enrolly.EduDictionary.Application.Extensions;

public static class ImportSummaryExtensions
{
    public static void AddStats(this ImportSummary importSummary, SyncStats stats)
    {
        importSummary.Received += stats.Received;
        importSummary.Added    += stats.Added;
        importSummary.Updated  += stats.Updated;
        importSummary.Removed  += stats.Deleted;
    }
}