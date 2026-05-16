using BillingService.Application.Billing.GetBillingPeriod;
using MediatR;

namespace BillingService.Application.Export;

public sealed record ExportBillingPeriodPdfQuery(Guid PeriodId, string Format) : IRequest<ExportBillingPeriodFileResult?>;

public sealed record ExportBillingPeriodFileResult(byte[] Content, string ContentType, string FileName);

public sealed class ExportBillingPeriodPdfQueryHandler(ISender sender)
    : IRequestHandler<ExportBillingPeriodPdfQuery, ExportBillingPeriodFileResult?>
{
    public async Task<ExportBillingPeriodFileResult?> Handle(
        ExportBillingPeriodPdfQuery request,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only pdf is supported for billing period export.");

        var period = await sender.Send(new GetBillingPeriodQuery(request.PeriodId), cancellationToken);
        if (period is null)
            return null;

        var bytes = BillingPeriodPdfExporter.Build(period);
        return new ExportBillingPeriodFileResult(
            bytes,
            "application/pdf",
            $"billing-period-{period.Year}-{period.Month:D2}.pdf");
    }
}
