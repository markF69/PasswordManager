using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager.Model
{
    internal class Category
    {
        public int Id { get; set; }
        public String Name { get; set; } = "";
        public List<Entry> Entries { get; set; } = new();
    }
}
