using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using PasswordManager.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager.Service
{
    internal class RegistrationService
    {
        public static (bool Result, string? Error) Register(string username, string password)
        {
            using var db = new PasswordManagerDbContext();
            // password check -> dal postoji check -> registracija
            if (!PassCheck(password)) {
                return (false, "Password does not fulfill all requirements");
            }
            if (!UserNotNull(username))
            {
                return (false, "Username can't be empty");
            }
            if (UserExistsCheck(username, db))
            {
                return (false, "Username already exists");
            }

            // microsoft zahteva da se pasuje user obj kao parametar pa mora ovako iskomplikovano
            var newUser = new Model.User { Username = username };
            var hasher = new PasswordHasher<Model.User>();
            newUser.PassHash = hasher.HashPassword(newUser, password);

            db.Add(newUser);
            db.SaveChanges();
            return (true,null); // proslo bez problema
        }

        private static bool PassCheck(string? password)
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
        private static bool UserExistsCheck(string username, PasswordManagerDbContext db)
        {
            return db.UsersTable.Any(user => user.Username == username);
        }
        private static bool UserNotNull(string? username)
        {
            return username is not null;
        }
    }
}
