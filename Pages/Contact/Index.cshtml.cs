using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;
using proiect_medii_bun.Models;
using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Pages.Contact
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        // schimb? aici emailul adminului dac? vrei altul
        private const string AdminEmail = "admin@serviceauto.ro";

        public IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Message> Conversation { get; set; } = new List<Message>();

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Required]
            [StringLength(1000)]
            public string Content { get; set; } = "";
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadConversationAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadConversationAsync();
                return Page();
            }

            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Challenge();

            var admin = await _userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, "Admin user nu exista (verifica AdminEmail).");
                await LoadConversationAsync();
                return Page();
            }

            _context.Messages.Add(new Message
            {
                SenderUserId = me.Id,
                ReceiverUserId = admin.Id,
                Content = Input.Content,
                SentAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        private async Task LoadConversationAsync()
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return;

            var admin = await _userManager.FindByEmailAsync(AdminEmail);
            if (admin == null) return;

            Conversation = await _context.Messages
                .Where(m =>
                    (m.SenderUserId == me.Id && m.ReceiverUserId == admin.Id) ||
                    (m.SenderUserId == admin.Id && m.ReceiverUserId == me.Id))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }
    }
}
