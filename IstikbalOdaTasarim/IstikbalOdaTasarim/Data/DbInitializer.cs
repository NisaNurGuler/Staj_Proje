using IstikbalOdaTasarimAsistani;
using IstikbalOdaTasarimAsistani.Data;
using IstikbalOdaTasarimAsistani.Helpers;
using IstikbalOdaTasarimAsistani.Models;
using IstikbalOdaTasarimAsistani.Models.Entities;
using System.Security.Cryptography;
using System.Text;

namespace IstikbalOdaTasarimAsistani.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            await context.Database.EnsureCreatedAsync();
            if (!context.Users.Any())
            {
                string rawPassword = "Admin123!";
                string passwordHash;
                using(var sha256=SHA256.Create())
                {
                    var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawPassword));
                    passwordHash = Convert.ToBase64String(bytes);
                }

                var adminUser = new User
                {
                    KullaniciAdi = "admin",
                    SifreHash = passwordHash,
                    Role = "Admin"
                };
                await context.Users.AddAsync(adminUser);
                await context.SaveChangesAsync();
            }
        }
    }
}
