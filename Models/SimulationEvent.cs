namespace TheTrustedMessage.Models;

public sealed record SimulationEvent(
    string Id,
    int StudentId,
    string SessionId,
    string SenderOrigin,
    string TargetOrigin,
    string MessageKind,
    bool OriginWasTrusted,
    bool VulnerableHandlerAccepted,
    bool JavaScriptExecuted,
    DateTimeOffset Timestamp);
