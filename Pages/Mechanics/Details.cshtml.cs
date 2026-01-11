using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Mechanics
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Mechanic Mechanic { get; set; } = default!;
        public IList<Review> Reviews { get; set; } = new List<Review>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var mech = await _context.Mechanics.FirstOrDefaultAsync(m => m.Id == id);
            if (mech == null) return NotFound();

            Mechanic = mech;

            Reviews = await _context.Reviews
                .Where(r => r.MechanicId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}
