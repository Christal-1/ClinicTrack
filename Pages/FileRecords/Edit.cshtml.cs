using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClinicTrack.Web.Models;
using ClinicTrack.Web.Data;

namespace ClinicTrack.Web.Pages.FileRecords
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FileRecord FileRecord { get; set; } = new();

        public List<SelectListItem> ClerkOptions { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            FileRecord = await _context.FileRecords.FindAsync(id);

            if (FileRecord == null)
            {
                return NotFound();
            }

            LoadClerkOptions();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadClerkOptions(); // Repopulate on postback
                return Page();
            }

            _context.Attach(FileRecord).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "File record updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.FileRecords.Any(e => e.Id == FileRecord.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("/FileRecords/Index");
        }

        private void LoadClerkOptions()
        {
            ClerkOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "Alice", Text = "Alice" },
                new SelectListItem { Value = "Bob", Text = "Bob" },
                new SelectListItem { Value = "Charlie", Text = "Charlie" }
            };
        }
    }
}
