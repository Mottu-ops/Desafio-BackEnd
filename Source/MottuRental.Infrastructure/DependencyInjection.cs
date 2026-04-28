using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MottuRental.Domain.Repositories;
using MottuRental.Application.Interfaces;
using MottuRental.Infrastructure.Context;
using MottuRental.Infrastructure.Repositories;
using MottuRental.Infrastructure.Messaging;
using System.Data;
using Npgsql;

namespace MottuRental.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(connectionString));

            services.AddScoped<IMotorcycleRepository, MotorcycleRepository>();

            services.AddSingleton<IMessagingService, RabbitMqService>();

            return services;
        }
    }
}