using PasswordManager.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager.Service
{
    internal class Helper
    {
        // klasa drzi zajednicke metode za login/register
        public static bool PassCheck(string? password)
        {
            if (password == null || password.Length < 8 || password.Length > 32)
            {
                return false;
            }

            bool hasUppercase = false;
            bool hasNumber = false;
            bool hasSpecialCharacter = false;

            foreach (char character in password)
            {
                if (char.IsUpper(character))
                {
                    hasUppercase = true;
                }
                else if (char.IsDigit(character))
                {
                    hasNumber = true;
                }
                else if (char.IsPunctuation(character) || char.IsSymbol(character))
                {
                    hasSpecialCharacter = true;
                }
            }

            return hasUppercase && hasNumber && hasSpecialCharacter;
        }
        public static bool UserExistsCheck(string username, PasswordManagerDbContext db)
        {
            return db.UsersTable.Any(user => user.Username == username);
        }
        public static bool UserNotNull(string? username)
        {
            return !string.IsNullOrWhiteSpace(username);
        }
    }
}
