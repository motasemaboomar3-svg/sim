using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleMessagesApp.Data;
using SimpleMessagesApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace SimpleMessagesApp.Pages
{
    public class MessagesModel : PageModel
    {
        private readonly AppDbContext _db;
        public List<Message> Messages { get; set; }

        public MessagesModel(AppDbContext db) { _db = db; }

        public void OnGet()
        {
            Messages = _db.Messages.OrderByDescending(m => m.Id).ToList();
        }
    }
}
