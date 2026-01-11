using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;

namespace proiect_medii_bun.Pages.Mechanics
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Mechanic> Mechanics { get; set; } = new List<Mechanic>();

        public async Task OnGetAsync()
        {
            Mechanics = await _context.Mechanics.ToListAsync();
        }
    }
}
