
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TypeLearnDesktopApp.Data;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Services
{
    public class AuthService
    {
        public async Task<bool> RegisterUser(
            string name,
            string email,
            string password)
        {
            using var db = new AppDbContext();

            email = email.Trim().ToLowerInvariant();

            bool exists = await db.Users.AnyAsync(
                u => u.Email == email);

            if (exists)
                return false;

            User user = new User
            {
                FullName = name.Trim(),
                Email = email,
                PasswordHash = HashPassword(password),
                CreatedAt = DateTime.UtcNow,
                SessionTimeoutMinutes = 15
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<User> LoginUser(
            string email,
            string password)
        {
            using var db = new AppDbContext();

            email = email.Trim().ToLowerInvariant();

            User? user = await db.Users.FirstOrDefaultAsync(
                u => u.Email == email);

            if (user == null)
                return null;

            bool valid = VerifyPassword(
                password, user.PasswordHash);

            return valid ? user : null;
        }

        // CHANGE PASSWORD
        public async Task<bool> ChangePasswordAsync(
            int userId,
            string currentPassword,
            string newPassword)
        {
            using var db = new AppDbContext();

            User? user = await db.Users.FindAsync(userId);

            if (user == null)
                return false;

            if (!VerifyPassword(
                currentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = HashPassword(newPassword);

            await db.SaveChangesAsync();

            return true;
        }

        // SAVE SESSION TIMEOUT
        public async Task<bool> UpdateSessionTimeoutAsync(
            int userId,
            int timeoutMinutes)
        {
            if (timeoutMinutes != 5 &&
                timeoutMinutes != 10 &&
                timeoutMinutes != 15 &&
                timeoutMinutes != 30 &&
                timeoutMinutes != 60)
            {
                return false;
            }

            using var db = new AppDbContext();

            User? user = await db.Users.FindAsync(userId);

            if (user == null)
                return false;

            user.SessionTimeoutMinutes = timeoutMinutes;

            await db.SaveChangesAsync();

            return true;
        }

        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32);

            return $"{Convert.ToBase64String(salt)}:" +
                   $"{Convert.ToBase64String(hash)}";
        }

        private bool VerifyPassword(
            string password,
            string storedHash)
        {
            try
            {
                string[] parts = storedHash.Split(':');

                if (parts.Length != 2)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(parts[0]);

                byte[] originalHash =
                    Convert.FromBase64String(parts[1]);

                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    600000,
                    HashAlgorithmName.SHA256,
                    32);

                return CryptographicOperations.FixedTimeEquals(
                    originalHash, newHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
