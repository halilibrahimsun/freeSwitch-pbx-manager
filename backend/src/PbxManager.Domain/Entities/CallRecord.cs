using PbxManager.Domain.Common;

namespace PbxManager.Domain.Entities;

public sealed class CallRecord : BaseEntity
{
    public string UUID { get; set; } = string.Empty;
    public string Caller { get; set; } = string.Empty;
    public string Callee { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? AnswerTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int Duration { get; set; }
    public int BillDuration { get; set; }
    public string? HangupCause { get; set; }
    public string? RecordingPath { get; set; }
    public bool RecordingExists { get; set; }
    public string CallStatus { get; set; } = "Started";
    public Recording? Recording { get; set; }
}
