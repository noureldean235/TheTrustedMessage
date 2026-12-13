using System.ComponentModel.DataAnnotations;

namespace TheTrustedMessage.DTOs;

// The simulator intentionally accepts a fixed scenario label, not raw code or arbitrary URLs.
public sealed class MessageSimulationRequest
{
    [Required]
    public string SenderOrigin { get; set; } = "";

    [Required]
    public string TargetOrigin { get; set; } = "";

    [Required]
    public string MessageKind { get; set; } = "";
}
