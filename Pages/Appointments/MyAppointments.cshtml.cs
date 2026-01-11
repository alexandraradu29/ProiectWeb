using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Appointments
{
    [Authorize] // client logat (?i mecanic/admin pot vedea dac? vrei, dar logic e pt client)
    public class MyAppointmentsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MyAppointmentsModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Appointment> Pending { get; set; } = new();
        public List<Appointment> Refused { get; set; } = new();
        public List<Appointment> Completed { get; set; } = new();
        public List<Appointment> AcceptedUpcoming { get; set; } = new();


        // ca s? ?tim dac? deja s-a dat rating
        public HashSet<int> RatedAppointmentIds { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            var all = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Mechanic)
                .Where(a => a.ClientUserId == userId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            // ratings deja date
            RatedAppointmentIds = (await _context.MechanicRatings
                    .Where(r => r.ClientUserId == userId)
                    .Select(r => r.AppointmentId)
                    .ToListAsync())
                .ToHashSet();

            Pending = all.Where(a => a.Status == AppointmentStatus.Pending).ToList();
            Refused = all.Where(a => a.Status == AppointmentStatus.Refused).ToList();
            AcceptedUpcoming = all.Where(a => a.Status == AppointmentStatus.Accepted && a.AppointmentDate >= DateTime.Now)
                                   .OrderBy(a => a.AppointmentDate)
                                   .ToList();


            Completed = all.Where(a =>
                    a.Status == AppointmentStatus.Accepted &&
                    a.AppointmentDate < DateTime.Now)
                .ToList();
        }
    }
}
