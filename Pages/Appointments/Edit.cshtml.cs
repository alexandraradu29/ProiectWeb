using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Appointments
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public SelectList Services { get; set; } = default!;
        public SelectList Mechanics { get; set; } = default!;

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

            // Owner-only
            if (appt.ClientUserId != userId) return Forbid();

            // Pending-only
            if (appt.Status != AppointmentStatus.Pending)
            {
                ErrorMessage = "You can edit only pending appointments.";
                Appointment = appt;
                await LoadDropdownsAsync();
                return Page();
            }

            Appointment = appt;
            await LoadDropdownsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            // Lu?m din DB (nu Attach)
            var apptToUpdate = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (apptToUpdate == null) return NotFound();

            // Owner-only
            if (apptToUpdate.ClientUserId != userId) return Forbid();

            // Pending-only
            if (apptToUpdate.Status != AppointmentStatus.Pending)
            {
                ErrorMessage = "You can edit only pending appointments.";
                Appointment = apptToUpdate;
                await LoadDropdownsAsync();
                return Page();
            }

            // Update doar câmpurile permise
            bool ok = await TryUpdateModelAsync(
                apptToUpdate,
                "Appointment",
                a => a.ServiceId,
                a => a.MechanicId,
                a => a.AppointmentDate,
                a => a.Notes
            );

            if (!ok)
            {
                Appointment = apptToUpdate;
                await LoadDropdownsAsync();
                return Page();
            }

            // Validare: nu l?s?m dou? program?ri în acela?i slot (mecanic + date/time)
            bool slotTaken = await _context.Appointments.AnyAsync(a =>
                a.Id != apptToUpdate.Id &&
                a.MechanicId == apptToUpdate.MechanicId &&
                a.AppointmentDate == apptToUpdate.AppointmentDate &&
                a.Status != AppointmentStatus.Refused
            );

            if (slotTaken)
            {
                ModelState.AddModelError(string.Empty, "This time slot is already reserved for the selected mechanic.");
                Appointment = apptToUpdate;
                await LoadDropdownsAsync();
                return Page();
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./MyAppointments");
        }

        private async Task LoadDropdownsAsync()
        {
            var services = await _context.Services
                .OrderBy(s => s.Name)
                .ToListAsync();

            var mechanics = await _context.Mechanics
                .OrderBy(m => m.FullName)
                .ToListAsync();

            Services = new SelectList(services, "Id", "Name");
            Mechanics = new SelectList(mechanics, "Id", "FullName");
        }
    }
}
