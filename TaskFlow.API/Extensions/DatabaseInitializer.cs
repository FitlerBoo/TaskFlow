using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.API.Extensions
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeDatabase(this WebApplication app)
        {
            var logger = app.Logger;

            try
            {
                logger.LogInformation("Starting database initialization...");

                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                await WaitForDatabaseAsync(context, logger);

                await ApplyMigrationsAsync(context, logger);

                logger.LogInformation("Database initialized successfully");
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Database initialization failed");
                throw;
            }
        }

        private static async Task ApplyMigrationsAsync(ApplicationDbContext context, ILogger logger)
        {
            if (!await context.Database.CanConnectAsync())
                await CreateDatabase(context, logger);

            var pendingMigration = await context.Database.GetPendingMigrationsAsync();

            if (pendingMigration.Any())
            {
                logger.LogInformation("Applying {count} pending migrations...", pendingMigration.Count());

                await context.Database.MigrateAsync();
                logger.LogInformation("Migration applied");
            }
            else
            {
                logger.LogInformation("No pending migrations");
            }
        }

        private static async Task CreateDatabase(ApplicationDbContext context, ILogger logger)
        {
            logger.LogWarning("Database doesn't exist or cannot connect");

            try
            {
                await context.Database.EnsureCreatedAsync();
                logger.LogInformation("Database created");
                return;
            }
            catch (OperationCanceledException ex)
            {
                logger.LogError(ex, "Database cannot be created");
            }
        }

        private static async Task WaitForDatabaseAsync(ApplicationDbContext context, ILogger logger)
        {
            const int maxReties = 5;
            const int delaySeconds = 2;

            for (int i = 1; i <= maxReties; i++)
            {
                try
                {
                    if(await context.Database.CanConnectAsync())
                    {
                        logger.LogInformation("Database connection established");
                        return;
                    }
                }
                catch (Exception ex) when (i < maxReties)
                {
                    logger.LogWarning(ex,
                        @"Attempt {Attempt}/{maxRetries} failed. Retrying in {delay}s...",
                        i, maxReties, delaySeconds);
                }
            }
            throw new InvalidOperationException("Could not connect to database after multiple attempts");
        }
    }
}
