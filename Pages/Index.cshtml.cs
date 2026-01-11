using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Service>
    Services
        { get; set; } = new List<Service>
        ();
        public IList<Mechanic>
            Mechanics
        { get; set; } = new List<Mechanic>
                ();

        public async Task OnGetAsync()
        {
            Services = await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();

            Mechanics = await _context.Mechanics
            .OrderBy(m => m.FullName)
            .ToListAsync();
        }
    }
}
