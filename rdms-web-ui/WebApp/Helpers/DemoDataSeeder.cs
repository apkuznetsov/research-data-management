using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WebappDb;

namespace Webapp.Helpers
{
    /// <summary>
    /// Creates a single demo administrator from environment variables on startup.
    /// RDMS_SEED_PASSWORD is required; without it seeding is skipped (no secrets in the repo).
    /// </summary>
    public static class DemoDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DemoDataSeeder");
            var config = services.GetRequiredService<IConfiguration>();
            var userManager = services.GetRequiredService<UserManager<Users>>();
            var db = services.GetRequiredService<WebappdbContext>();

            // Reference tables are empty in a fresh database; the UI needs at least
            // one communication protocol to create sensors.
            if (!await db.CommunicationProtocols.AnyAsync())
            {
                db.CommunicationProtocols.AddRange(
                    new CommunicationProtocols { ProtocolName = "TCP" },
                    new CommunicationProtocols { ProtocolName = "UDP" },
                    new CommunicationProtocols { ProtocolName = "MQTT" });
                await db.SaveChangesAsync();
            }

            var email = config["RDMS_SEED_EMAIL"] ?? "admin@example.com";
            var password = Environment.GetEnvironmentVariable("RDMS_SEED_PASSWORD")
                           ?? config["RDMS_SEED_PASSWORD"];

            if (string.IsNullOrEmpty(password))
            {
                logger.LogWarning("RDMS_SEED_PASSWORD is not set — demo administrator was not created. " +
                                  "Register users through the /Account/Register page.");
                return;
            }

            if (await userManager.FindByNameAsync(email) != null)
            {
                return;
            }

            var user = new Users
            {
                UserName = email,
                Email = email,
                Surname = "Demo",
                Forename = "Admin",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                logger.LogInformation("Created demo administrator {Email}.", email);
            }
            else
            {
                logger.LogError("Failed to create demo administrator: {Errors}",
                    string.Join("; ", System.Linq.Enumerable.Select(result.Errors, e => e.Description)));
            }
        }
    }
}
