using Enrolly.Contracts.Events.Events.Admissions;
using Enrolly.Documents.Infrastructure.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Enrolly.Documents.Infrastructure.Consumers.Admissions;

public class AdmissionStatusOpenedConsumer : IConsumer<AdmissionStatusOpenedEvent>
{
    private readonly ILogger<AdmissionStatusOpenedConsumer> _logger;
    private readonly DocumentsDbContext _context;
    
    public AdmissionStatusOpenedConsumer(ILogger<AdmissionStatusOpenedConsumer> logger, DocumentsDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task Consume(ConsumeContext<AdmissionStatusOpenedEvent> context)
    {
        _logger.LogInformation("Consuming {event}", nameof(AdmissionStatusOpenedEvent));
        
        var applicant = await _context.Applicants
            .FirstOrDefaultAsync(a => a.Id == context.Message.ApplicantId);

        if (applicant is not null)
        {
            applicant.IsAdmissionActive = true;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Admission of applicant with Id {id} status opened", context.Message.ApplicantId);
        }
        else
        {
            _logger.LogInformation("Applicant with Id {Id} not found", context.Message.ApplicantId);
        }
    }
}