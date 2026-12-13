using TheTrustedMessage.Models;

namespace TheTrustedMessage.Data;

public sealed class LabStore
{
    public List<LabUser> Users { get; } =
    [
        new(1, "ahmed_student", "student@trusted-message.test",
            "Student-Local-2026!", "Student"),
        new(2, "reviewer_01", "reviewer@trusted-message.test",
            "Reviewer-Local-2026!", "ScholarshipReviewer")
    ];

    public Dictionary<int, LabProgress> Progress { get; } = [];
    public List<SimulationEvent> Events { get; } = [];

    public LabProgress GetProgress(int userId)
    {
        if (!Progress.TryGetValue(userId, out var progress))
        {
            progress = new LabProgress();
            Progress[userId] = progress;
        }

        return progress;
    }

    public void Reset(int userId)
    {
        Progress[userId] = new LabProgress();
        Events.RemoveAll(item => item.StudentId == userId);
    }
}
