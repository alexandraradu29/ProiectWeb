using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;
using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Pages.Mechanics
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Input pentru formular
        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string UserEmail { get; set; } = "";

            [Required]
            [StringLength(120)]
            public string FullName { get; set; } = "";

            [StringLength(120)]
            public string? Specialization { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // g?sim user-ul dup? email
            var user = await _userManager.FindByEmailAsync(Input.UserEmail);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Nu exist? utilizator cu acest email. Creeaz? mai întâi contul mecanicului.");
                return Page();
            }

            // nu permitem duplicat: acela?i user s? fie mecanic de 2 ori
            bool exists = await _context.Mechanics.AnyAsync(m => m.UserId == user.Id);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Acest utilizator este deja înregistrat ca mecanic.");
                return Page();
            }

            var mechanic = new Mechanic
            {
                UserId = user.Id,
                FullName = Input.FullName,
                Specialization = Input.Specialization,
                Rating = 0
            };

            _context.Mechanics.Add(mechanic);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
