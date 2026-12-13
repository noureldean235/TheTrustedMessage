namespace TheTrustedMessage.Models;

public sealed class LabProgress
{
    public bool Started { get; set; }
    public string? SessionId { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public bool MessageHandlerInspected { get; set; }
    public bool MessageSourceInspected { get; set; }
    public bool SinkInspected { get; set; }
    public bool MessageSimulationSent { get; set; }
    public bool DomXssSimulationConfirmed { get; set; }
    public bool Completed { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? LastSimulationId { get; set; }
}
