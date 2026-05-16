namespace Bus.BuildingBlocks.Observability;

public sealed class ObservabilityOptions
{
    public const string SectionName = "Observability";

    public string ServiceName { get; set; } = "BusSystem";
    public string? SeqServerUrl { get; set; }
    public string? OtlpEndpoint { get; set; }
    public bool EnablePrometheusMetrics { get; set; }
}
