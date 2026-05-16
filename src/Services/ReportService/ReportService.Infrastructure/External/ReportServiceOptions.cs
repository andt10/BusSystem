namespace ReportService.Infrastructure.External;

public sealed class ReportServiceOptions
{
    public string BillingBaseUrl { get; set; } = "http://localhost:5104";
    public string SchedulingBaseUrl { get; set; } = "http://localhost:5105";
    public string RouteBaseUrl { get; set; } = "http://localhost:5101";
    public string VehicleBaseUrl { get; set; } = "http://localhost:5103";
}
