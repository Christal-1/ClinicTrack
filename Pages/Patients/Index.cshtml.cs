using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClinicTrack.Web.Data;
using ClinicTrack.Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicTrack.Web.Pages.Patients
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Patient> Patients { get; set; } = new List<Patient>();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public async Task OnGetAsync(int? pageNumber)
        {
            if (pageNumber.HasValue && pageNumber > 0)
                CurrentPage = pageNumber.Value;

            var query = _context.Patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                query = query.Where(p => p.FullName.Contains(SearchString));
            }

            var totalRecords = await query.CountAsync();

            TotalPages = (int)System.Math.Ceiling(totalRecords / (double)PageSize);

            Patients = await query
                .OrderBy(p => p.FullName)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patient deleted successfully.";

            // Redirect to current page preserving search/filter
            return RedirectToPage(new { pageNumber = CurrentPage, searchString = SearchString });
        }
    }
}
