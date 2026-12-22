using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace PasswordManager.Model
{
    internal class Entry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EntryName { get; set; } = "";
        public string URL { get; set; } = "";
        public string URLUser { get; set; } = "";
        public string URLPass { get; set; } = "";
        public string Note { get; set; } = "";
        public Category Category { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
