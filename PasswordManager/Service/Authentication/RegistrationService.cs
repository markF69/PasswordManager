using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PasswordManager.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace PasswordManager.Service
{
    internal class RegistrationService
    {
        private readonly IDbContextFactory<PasswordManagerDbContext> _contextFactory;

        public RegistrationService(IDbContextFactory<PasswordManagerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public (bool Result, string? Error) Register(string username, string password)
        {
            //using var db = new PasswordManagerDbContext();
            using var db = _contextFactory.CreateDbContext();
            // password check -> dal postoji check -> registracija
            if (!Helper.PassCheck(password)) {
                return (false, "Password does not fulfill all requirements");
            }
            if (!Helper.UserNotNull(username))
            {
                return (false, "Username can't be empty");
            }
            if (Helper.UserExistsCheck(username, db))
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
    }
}
