using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.MechanicsArea
{
    [Authorize(Roles = "Mechanic")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public int? MechanicEntityId { get; set; }

        public List<Appointment> PendingAppointments { get; set; } = new();

        // Agenda: grupat? pe zi
        public List<AgendaDay> Agenda { get; set; } = new();

        public class AgendaDay
        {
            public DateTime Date { get; set; }   // doar data (f?r? timp)
            public List<Appointment> Items { get; set; } = new();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            // g?sim mecanicul din tabelul Mechanics care corespunde userului logat
            var mech = await _context.Mechanics.FirstOrDefaultAsync(m => m.UserId == userId);
            if (mech == null)
            {
                // dac? nu e legat, nu are ce vedea (mai târziu putem face un mesaj frumos)
                return Page();
            }

            MechanicEntityId = mech.Id;

            // 1) Pending (sus)
            PendingAppointments = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Mechanic)
                .Where(a => a.MechanicId == mech.Id && a.Status == AppointmentStatus.Pending)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            // 2) Agenda (jos) – Accepted, în viitor (ca s? fie “ce urmeaz?”)
            var acceptedUpcoming = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Mechanic)
                .Where(a => a.MechanicId == mech.Id
                            && a.Status == AppointmentStatus.Accepted
                            && a.AppointmentDate >= DateTime.Now)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            Agenda = acceptedUpcoming
                .GroupBy(a => a.AppointmentDate.Date)
                .Select(g => new AgendaDay
                {
                    Date = g.Key,
                    Items = g.OrderBy(x => x.AppointmentDate).ToList()
                })
                .OrderBy(d => d.Date)
                .ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAcceptAsync(int id)
        {
            var userId = _userManager.GetUserId(User);
            var mech = await _context.Mechanics.FirstOrDefaultAsync(m => m.UserId == userId);
            if (mech == null) return RedirectToPage();

            var appt = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appt == null) return RedirectToPage();

            // securitate: mecanicul poate modifica doar program?rile lui
            if (appt.MechanicId != mech.Id) return Forbid();

            appt.Status = AppointmentStatus.Accepted;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRefuseAsync(int id)
        {
            var userId = _userManager.GetUserId(User);
            var mech = await _context.Mechanics.FirstOrDefaultAsync(m => m.UserId == userId);
            if (mech == null) return RedirectToPage();

            var appt = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appt == null) return RedirectToPage();

            if (appt.MechanicId != mech.Id) return Forbid();

            appt.Status = AppointmentStatus.Refused;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
