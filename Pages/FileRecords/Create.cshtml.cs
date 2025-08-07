using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClinicTrack.Web.Data;
using ClinicTrack.Web.Models;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ClinicTrack.Web.Pages.FileRecords
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FileRecord FileRecord { get; set; } = new();

        public List<SelectListItem> PatientOptions { get; set; } = new();

        public List<string> ClerkOptions { get; set; } = new() { "Alice", "Bob", "Charlie" };

        public async Task<IActionResult> OnGetAsync()
        {
            PatientOptions = await _context.Patients
                .Select(p => new SelectListItem
                {
                    Value = p.FullName,
                    Text = p.FullName
                })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reload dropdowns in case of error
                PatientOptions = await _context.Patients
                    .Select(p => new SelectListItem
                    {
                        Value = p.FullName,
                        Text = p.FullName
                    })
                    .ToListAsync();

                ClerkOptions = new List<string> { "Alice", "Bob", "Charlie" };

                return Page();
            }

            _context.FileRecords.Add(FileRecord);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "File record created successfully.";

            return RedirectToPage("Index");
        }
    }
}
