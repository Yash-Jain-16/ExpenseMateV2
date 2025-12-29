using Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace Web.Api.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        using ExpenseMateDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<ExpenseMateDbContext>();

        dbContext.Database.Migrate();
    }
}
