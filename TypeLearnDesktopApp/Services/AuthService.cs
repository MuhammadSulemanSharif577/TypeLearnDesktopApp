
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TypeLearnDesktopApp.Data;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Services
{
    public class AuthService
    {
        // REGISTER USER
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

            string hash = HashPassword(password);

            User user = new User
            {
                FullName = name.Trim(),
                Email = email,
                PasswordHash = hash,
                CreatedAt = DateTime.UtcNow
            };

            db.Users.Add(user);

            await db.SaveChangesAsync();

            return true;
        }

        // LOGIN USER
        public async Task<User> LoginUser(
            string email,
            string password)
        {
            using var db = new AppDbContext();

            email = email.Trim().ToLowerInvariant();

            User user = await db.Users.FirstOrDefaultAsync(
                u => u.Email == email);

            if (user == null)
                return null;

            bool valid = VerifyPassword(
                password, user.PasswordHash);

            return valid ? user : null;
        }

        // PASSWORD HASHING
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

        // PASSWORD VERIFICATION
        private bool VerifyPassword(
            string password, string storedHash)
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
