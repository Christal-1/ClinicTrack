// Models/FileAuditLog.cs
using System;

namespace ClinicTrack.Web.Models;

public class FileAuditLog
{
    public int Id { get; set; }
    public int FileRecordId { get; set; }
    public FileRecord? FileRecord { get; set; }
    public string ActionTaken { get; set; } = string.Empty; // Checked out, Returned, Missing
    public string PerformedBy { get; set; } = string.Empty; // UserId or name
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
