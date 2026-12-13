using TheTrustedMessage.Data;
using TheTrustedMessage.Models;

namespace TheTrustedMessage.Services;

public sealed class TrustedMessageWorkflow(
    LabStore store,
    IConfiguration configuration)
{
    private static readonly HashSet<string> AllowedMessageKinds =
    [
        "ExternalAnnouncementLink",
        "UnsupportedUrlSchemeMarker"
    ];

    public SimulationEvent RunSimulation(
        int studentId,
        string sessionId,
        string senderOrigin,
        string targetOrigin,
        string messageKind)
    {
        var previewOrigin = configuration["Lab:PreviewOrigin"]!;
        var trustedSenderOrigin = configuration["Lab:TrustedSenderOrigin"]!;

        if (!AllowedMessageKinds.Contains(messageKind))
            throw new ArgumentException("Unsupported message scenario.");

        if (!string.Equals(targetOrigin, previewOrigin, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Target origin must be the lab Announcement Preview origin.");

        if (!Uri.TryCreate(senderOrigin, UriKind.Absolute, out var senderUri) ||
            (senderUri.Scheme != Uri.UriSchemeHttps && senderUri.Scheme != Uri.UriSchemeHttp))
            throw new ArgumentException("Sender origin must be a valid HTTP(S) origin.");

        if (senderUri.AbsolutePath != "/" || senderUri.Query.Length > 0 || senderUri.Fragment.Length > 0)
            throw new ArgumentException("Provide an origin only, without path, query, or fragment.");

        var originTrusted = string.Equals(
            senderOrigin.TrimEnd('/'),
            trustedSenderOrigin.TrimEnd('/'),
            StringComparison.OrdinalIgnoreCase);

        // Models the intentionally weak lab handler: it accepts an untrusted sender.
        // This is only a recorded simulation event. No browser code is executed.
        var acceptedByVulnerableModel = !originTrusted;

        var simulationEvent = new SimulationEvent(
            Id: Guid.NewGuid().ToString("N"),
            StudentId: studentId,
            SessionId: sessionId,
            SenderOrigin: senderOrigin,
            TargetOrigin: targetOrigin,
            MessageKind: messageKind,
            OriginWasTrusted: originTrusted,
            VulnerableHandlerAccepted: acceptedByVulnerableModel,
            JavaScriptExecuted: false,
            Timestamp: DateTimeOffset.UtcNow);

        store.Events.Add(simulationEvent);

        if (acceptedByVulnerableModel)
        {
            var progress = store.GetProgress(studentId);
            progress.MessageSimulationSent = true;
            progress.DomXssSimulationConfirmed = true;
            progress.LastSimulationId = simulationEvent.Id;
        }

        return simulationEvent;
    }
}
