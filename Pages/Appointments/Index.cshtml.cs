using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;
using Microsoft.AspNetCore.Authorization;

namespace proiect_medii_bun.Pages.Appointments
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Appointment> Appointments { get; set; } = new List<Appointment>();

        public async Task OnGetAsync()
        {
            Appointments = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Mechanic)
                .ToListAsync();
        }
    }
}
