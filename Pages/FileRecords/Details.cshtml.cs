using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClinicTrack.Web.Data;
using ClinicTrack.Web.Models;

namespace ClinicTrack.Web.Pages.FileRecords
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public FileRecord? FileRecord { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            FileRecord = await _context.FileRecords.FindAsync(id);

            if (FileRecord == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
