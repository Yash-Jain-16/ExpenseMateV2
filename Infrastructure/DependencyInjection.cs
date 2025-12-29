using Application.Abstractions.Data;
using Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Infrastructure service registrations go here
            return services
                   .AddDataBase(configuration);
        }

        private static IServiceCollection AddDataBase(this IServiceCollection services, IConfiguration configuration)
        {
            // Database service registrations go here
            string? connectionString = configuration.GetConnectionString("ExpenseMateDBConnectionString");

            services.AddDbContext<ExpenseMateDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<IExpenseMateDbContext>(sp => sp.GetRequiredService<ExpenseMateDbContext>());

            return services;
        }
    }
}
