using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClinicTrack.Web.Data;
using ClinicTrack.Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicTrack.Web.Pages.FileRecords
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<FileRecord> FileRecords { get; set; } = new List<FileRecord>();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public async Task OnGetAsync(int? pageNumber)
        {
            if (pageNumber.HasValue && pageNumber > 0)
                CurrentPage = pageNumber.Value;

            var query = _context.FileRecords.AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(f => f.PatientFullName.Contains(SearchString));
            }

            var totalRecords = await query.CountAsync();

            TotalPages = (int)System.Math.Ceiling(totalRecords / (double)PageSize);

            FileRecords = await query
                .OrderByDescending(f => f.DateCreated)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var fileRecord = await _context.FileRecords.FindAsync(id);

            if (fileRecord == null)
            {
                return NotFound();
            }

            _context.FileRecords.Remove(fileRecord);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "File record deleted successfully.";

            // Preserve the current page and search string after deletion
            return RedirectToPage(new { pageNumber = CurrentPage, searchString = SearchString });
        }
    }
}
