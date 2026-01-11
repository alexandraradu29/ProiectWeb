using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Mechanics
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Mechanic Mechanic { get; set; } = default!;

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var mech = await _context.Mechanics.FirstOrDefaultAsync(m => m.Id == id);
            if (mech == null) return NotFound();

            Mechanic = mech;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var mech = await _context.Mechanics.FindAsync(id);
            if (mech == null) return RedirectToPage("./Index");

            // (Optional, recomandat) dac? ai appointments legate de mecanic, blocheaz? ?tergerea
            // Dac? nu ai înc? Appointment în DBContext, po?i comenta blocul ?sta.
            /*
            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.MechanicId == id);
            if (hasAppointments)
            {
                Mechanic = mech;
                ErrorMessage = "Nu po?i ?terge mecanicul: exist? program?ri asociate.";
                return Page();
            }
            */

            _context.Mechanics.Remove(mech);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
