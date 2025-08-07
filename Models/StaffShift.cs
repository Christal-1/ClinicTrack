// Models/StaffShift.cs
using System;

namespace ClinicTrack.Web.Models;

public class StaffShift
{
    public int Id { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Clerk, Nurse, Admin
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
