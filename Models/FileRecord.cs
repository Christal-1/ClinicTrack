using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicTrack.Web.Models
{
    public class FileRecord
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Patient Full Name")]
        public string PatientFullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "File Number")]
        public string FileNumber { get; set; } = string.Empty;

        [Display(Name = "Current Location")]
        public string CurrentLocation { get; set; } = string.Empty;

        [Display(Name = "Status")]
        public string Status { get; set; } = "Available";

        [Display(Name = "Last Moved")]
        public DateTime LastMoved { get; set; } = DateTime.Now;

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Display(Name = "Assigned Clerk")]
        public string AssignedClerk { get; set; } = string.Empty;

        public List<FileAuditLog> AuditLogs { get; set; } = new();
    }
}
