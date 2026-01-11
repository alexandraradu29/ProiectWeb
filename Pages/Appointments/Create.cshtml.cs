using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;
using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Pages.Appointments
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public SelectList ServicesList { get; set; } = default!;
        public SelectList MechanicsList { get; set; } = default!;

        // sloturi pentru UI (butoane)
        public List<string> AllSlots { get; set; } = new();
        public HashSet<string> TakenSlots { get; set; } = new();

        // ora selectata din butoane (ex: "10:30")
        [BindProperty]
        public string SelectedTime { get; set; } = "";

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Required]
            public int ServiceId { get; set; }

            [Required]
            public int MechanicId { get; set; }

            // doar data (fara ora)
            [Required]
            [DataType(DataType.Date)]
            public DateTime AppointmentDate { get; set; }

            [StringLength(500)]
            public string? Notes { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadDropdownsAsync();

            // default: maine
            Input.AppointmentDate = DateTime.Now.Date.AddDays(1);

            // optional: ora selectata default (doar vizual)
            SelectedTime = "10:00";

            // optional: selectam primul mecanic ca sa vedem sloturi imediat
            if (Input.MechanicId <= 0)
            {
                var firstMechanicId = await _context.Mechanics
                    .OrderBy(m => m.FullName)
                    .Select(m => m.Id)
                    .FirstOrDefaultAsync();

                if (firstMechanicId > 0)
                    Input.MechanicId = firstMechanicId;
            }

            // optional: selectam primul service ca sa nu fie gol
            if (Input.ServiceId <= 0)
            {
                var firstServiceId = await _context.Services
                    .OrderBy(s => s.Name)
                    .Select(s => s.Id)
                    .FirstOrDefaultAsync();

                if (firstServiceId > 0)
                    Input.ServiceId = firstServiceId;
            }

            if (Input.MechanicId > 0)
            {
                await LoadSlotsAsync(Input.AppointmentDate, Input.MechanicId);
            }
        }

        // REFRESH handler: se apeleaza automat cand schimbi service/mecanic/data
        public async Task<IActionResult> OnPostRefreshAsync()
        {
            await LoadDropdownsAsync();

            // NU vrem validari la refresh
            ModelState.Clear();

            if (Input.AppointmentDate == default)
                Input.AppointmentDate = DateTime.Now.Date.AddDays(1);

            if (Input.MechanicId > 0)
                await LoadSlotsAsync(Input.AppointmentDate, Input.MechanicId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadDropdownsAsync();

            // ca sa nu se goleasca sloturile la erori
            if (Input.MechanicId > 0 && Input.AppointmentDate != default)
            {
                await LoadSlotsAsync(Input.AppointmentDate, Input.MechanicId);
            }

            if (!ModelState.IsValid)
                return Page();

            if (string.IsNullOrWhiteSpace(SelectedTime))
            {
                ModelState.AddModelError(string.Empty, "Alege o or? pentru programare.");
                return Page();
            }

            if (!TimeSpan.TryParse(SelectedTime, out var ts))
            {
                ModelState.AddModelError(string.Empty, "Ora selectat? nu este valid?.");
                return Page();
            }

            // combinam data + ora selectata
            var selectedDateTime = Input.AppointmentDate.Date.Add(ts);

            if (selectedDateTime <= DateTime.Now)
            {
                ModelState.AddModelError(string.Empty, "Programarea trebuie s? fie în viitor.");
                return Page();
            }

            // durata serviciului ales (pentru overlap)
            var selectedService = await _context.Services.FirstOrDefaultAsync(s => s.Id == Input.ServiceId);
            var newDur = selectedService?.DurationMinutes ?? 60;

            var newStart = selectedDateTime;
            var newEnd = selectedDateTime.AddMinutes(newDur);

            // overlap: existingStart < newEnd && newStart < existingEnd (ignor Refused)
            bool overlap = await _context.Appointments
                .Include(a => a.Service)
                .AnyAsync(a =>
                    a.MechanicId == Input.MechanicId &&
                    a.AppointmentDate.Date == Input.AppointmentDate.Date &&
                    a.Status != AppointmentStatus.Refused &&
                    a.AppointmentDate < newEnd &&
                    newStart < a.AppointmentDate.AddMinutes(a.Service != null ? a.Service.DurationMinutes : 60)
                );

            if (overlap)
            {
                ModelState.AddModelError(string.Empty, "Ora selectat? se suprapune cu o alt? programare a mecanicului.");
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            var appointment = new Appointment
            {
                ClientUserId = user.Id,
                ServiceId = Input.ServiceId,
                MechanicId = Input.MechanicId,
                AppointmentDate = selectedDateTime,
                Notes = Input.Notes
                // Status ramane default (Pending) daca ai setat default in model / DB
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./MyAppointments");
        }

        private async Task LoadDropdownsAsync()
        {
            ServicesList = new SelectList(
                await _context.Services.OrderBy(s => s.Name).ToListAsync(),
                "Id", "Name"
            );

            MechanicsList = new SelectList(
                await _context.Mechanics.OrderBy(m => m.FullName).ToListAsync(),
                "Id", "FullName"
            );
        }

        // IMPORTANT: TakenSlots include durata programarilor existente (30-min steps)
        private async Task LoadSlotsAsync(DateTime date, int mechanicId)
        {
            // Program: 08:00 - 17:00 (ultimul slot incepe la 16:30)
            var start = new TimeSpan(8, 0, 0);
            var end = new TimeSpan(17, 0, 0);

            var slots = new List<string>();
            for (var t = start; t < end; t = t.Add(TimeSpan.FromMinutes(30)))
            {
                slots.Add($"{t.Hours:D2}:{t.Minutes:D2}");
            }
            AllSlots = slots;

            var appts = await _context.Appointments
                .Include(a => a.Service)
                .Where(a =>
                    a.MechanicId == mechanicId &&
                    a.AppointmentDate.Date == date.Date &&
                    a.Status != AppointmentStatus.Refused)
                .ToListAsync();

            var taken = new HashSet<string>();

            foreach (var a in appts)
            {
                var dur = a.Service?.DurationMinutes ?? 60;
                var apptStart = a.AppointmentDate;
                var apptEnd = a.AppointmentDate.AddMinutes(dur);

                for (var t = apptStart; t < apptEnd; t = t.AddMinutes(30))
                {
                    taken.Add(t.ToString("HH:mm"));
                }
            }

            TakenSlots = taken;
        }
    }
}
