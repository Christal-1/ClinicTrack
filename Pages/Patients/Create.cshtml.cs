using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClinicTrack.Web.Data;
using ClinicTrack.Web.Models;
using System.Threading.Tasks;

namespace ClinicTrack.Web.Pages.Patients
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Patient Patient { get; set; } = new();

        public void OnGet()
        {
            // Nothing special needed here for now
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Patients.Add(Patient);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patient created successfully!";

            return RedirectToPage("Index");
        }
    }
}
