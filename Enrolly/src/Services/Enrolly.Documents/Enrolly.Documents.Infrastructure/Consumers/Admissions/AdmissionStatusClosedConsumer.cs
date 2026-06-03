using Enrolly.Contracts.Events.Events.Admissions;
using Enrolly.Documents.Infrastructure.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Enrolly.Documents.Infrastructure.Consumers.Admissions;

public class AdmissionStatusClosedConsumer : IConsumer<AdmissionStatusClosedEvent>
{
    private readonly DocumentsDbContext _context;
    private readonly ILogger<AdmissionStatusClosedConsumer> _logger;
    
    public AdmissionStatusClosedConsumer(DocumentsDbContext context, ILogger<AdmissionStatusClosedConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<AdmissionStatusClosedEvent> context)
    {
        _logger.LogInformation("Consuming {Event}", nameof(AdmissionStatusClosedConsumer));

        var applicant = await _context.Applicants
            .FirstOrDefaultAsync(a => a.Id == context.Message.ApplicantId);

        if (applicant is not null)
        {
            applicant.IsAdmissionActive = false;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Admission status of applicant with Id {Id} closed",
                context.Message.ApplicantId);
        }
        else
        {
            _logger.LogInformation("Applicant with Id {id} not found", context.Message.ApplicantId);
        }
        
    }
}