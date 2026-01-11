using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Appointments
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DeleteModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var appt = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Mechanic)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appt == null) return NotFound();

            if (appt.ClientUserId != userId) return Forbid();

            if (appt.Status != AppointmentStatus.Pending)
            {
                ErrorMessage = "You can delete only pending appointments.";
            }

            Appointment = appt;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var appt = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appt == null) return RedirectToPage("./MyAppointments");

            if (appt.ClientUserId != userId) return Forbid();

            if (appt.Status != AppointmentStatus.Pending)
            {
                ErrorMessage = "You can delete only pending appointments.";
                Appointment = appt;
                return Page();
            }

            _context.Appointments.Remove(appt);
            await _context.SaveChangesAsync();

            return RedirectToPage("./MyAppointments");
        }
    }
}
