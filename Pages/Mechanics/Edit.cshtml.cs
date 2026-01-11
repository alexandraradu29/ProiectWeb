using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Mechanics
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Mechanic Mechanic { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var mech = await _context.Mechanics.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (mech == null) return NotFound();

            Mechanic = mech;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            // Lu?m mecanicul real din DB (important!)
            var mechToUpdate = await _context.Mechanics.FirstOrDefaultAsync(m => m.Id == id);
            if (mechToUpdate == null) return NotFound();

            // Update DOAR câmpurile din form (nu stric?m restul)
            bool ok = await TryUpdateModelAsync(
                mechToUpdate,
                "Mechanic",
                m => m.FullName,
                m => m.Specialization,
                m => m.Rating
            );

            if (!ok)
            {
                // ModelState are erori -> r?mâne pe pagin? ?i arat? erorile în validation-summary
                return Page();
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
