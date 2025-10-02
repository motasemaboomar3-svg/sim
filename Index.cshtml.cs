using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleMessagesApp.Data;
using SimpleMessagesApp.Models;

namespace SimpleMessagesApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        [BindProperty]
        public string Text { get; set; }

        public IndexModel(AppDbContext db) { _db = db; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrWhiteSpace(Text))
            {
                _db.Messages.Add(new Message { Text = Text });
                _db.SaveChanges();
            }
            return RedirectToPage("/Messages");
        }
    }
}
