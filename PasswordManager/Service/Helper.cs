using PasswordManager.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager.Service
{
    internal class Helper
    {
        // login/reg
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

        // manager - category
        public static bool CategoryNotNull(string? name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }
        public static bool CategoryNameLengthCheck(string name)
        {
            return name.Length <= 32;
        }
        public static bool CategoryExistsCheck(string name, PasswordManagerDbContext db)
        {
            return db.CategoriesTable.Any(category => category.Name == name);
        }

    }
}
