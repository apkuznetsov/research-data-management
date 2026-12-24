using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Webapp;
using WebappDb;

namespace RdmsTests
{
    /// <summary>
    /// Runs the RDMS host against a throwaway PostgreSQL container. The schema is
    /// migrated and demo data seeded here directly (idempotently), independently of
    /// whether the application entry point performs its own startup migration.
    /// </summary>
    public sealed class RdmsWebAppFactory : WebApplicationFactory<Program>
    {
        public const string SeedPassword = "Rdms-test-seed-1";
        public const string SeedEmail = "admin@example.com";

        private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
            .WithImage("postgres:14.2-alpine")
            .WithDatabase("webappdb")
            .WithUsername("rdms_test")
            .WithPassword("rdms_test_pw")
            .Build();

        private Task _initialization;

        public Task InitializeDatabaseAsync() => _initialization ??= Task.Run(async () =>
        {
            await _postgres.StartAsync();
            var connectionString = _postgres.GetConnectionString();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<WebappdbContext>(o => o.UseNpgsql(connectionString));
            services.AddIdentityCore<Users>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<WebappdbContext>();

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<WebappdbContext>();
            db.Database.Migrate();

            if (!await db.CommunicationProtocols.AnyAsync())
            {
                db.CommunicationProtocols.AddRange(
                    new CommunicationProtocols { ProtocolName = "TCP" },
                    new CommunicationProtocols { ProtocolName = "UDP" },
                    new CommunicationProtocols { ProtocolName = "MQTT" });
                await db.SaveChangesAsync();
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
            if (await userManager.FindByNameAsync(SeedEmail) == null)
            {
                var admin = new Users
                {
                    UserName = SeedEmail,
                    Email = SeedEmail,
                    Surname = "Demo",
                    Forename = "Admin",
                    EmailConfirmed = true,
                };
                var created = await userManager.CreateAsync(admin, SeedPassword);
                if (!created.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Seeding demo admin failed: " + string.Join("; ", created.Errors.Select(e => e.Description)));
                }
            }

            Environment.SetEnvironmentVariable("ConnectionStrings__WebappDbConnection", connectionString);
            Environment.SetEnvironmentVariable("RDMS_SEED_PASSWORD", SeedPassword);
        });

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _postgres.DisposeAsync().AsTask().GetAwaiter().GetResult();
                Environment.SetEnvironmentVariable("ConnectionStrings__WebappDbConnection", null);
                Environment.SetEnvironmentVariable("RDMS_SEED_PASSWORD", null);
            }
            base.Dispose(disposing);
        }
    }
}
