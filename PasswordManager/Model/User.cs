using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager.Model
{
    internal class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PassHash { get; set; } = ""; // string se hashuje pre nego sto se posalje u bazu
        public List<Entry> Entries { get; set; } = new();
    }
}
