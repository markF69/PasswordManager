using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PasswordManager.Data;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager.Service
{
    internal class LoginService
    {
        private readonly IDbContextFactory<PasswordManagerDbContext> _contextFactory;

        public LoginService(IDbContextFactory<PasswordManagerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public (bool Result, string? Error) Login(string username, string password)
        {
            //using var db = new PasswordManagerDbContext();
            using var db = _contextFactory.CreateDbContext();
            // check -> postoji -> login
            if (!Helper.PassCheck(password))
            {
                return (false, "Password does not fulfill all requirements");
            }
            if (!Helper.UserNotNull(username))
            {
                return (false, "Username can't be empty");
            }
            if (!Helper.UserExistsCheck(username, db))
            {
                return (false, "Username doesn't exist");
            }

            var user = db.UsersTable.FirstOrDefault(user => user.Username == username);
            var hasher = new PasswordHasher<Model.User>();
            var verification = hasher.VerifyHashedPassword(user, user.PassHash, password);

            if (verification == PasswordVerificationResult.Failed)
            {
                return (false, "Invalid username or password");
            }
            else if (verification == PasswordVerificationResult.Success)
            {
                return (true, "Successful login");
            }

            return (true, "Successful login, password should be rehashed"); // treca opcija
        }
    }
}
