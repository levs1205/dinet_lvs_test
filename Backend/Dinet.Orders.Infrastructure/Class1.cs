using Dinet.Orders.Domain.Interfaces;
using Dinet.Orders.Infrastructure.Data;
using Dinet.Orders.Infrastructure.Repositories;
using Dinet.Orders.Infrastructure.Services;
using Dinet.Orders.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dinet.Orders.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<DinetDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    builder => builder.MigrationsAssembly(typeof(DinetDbContext).Assembly.FullName)));

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            // Registrar servicio de fecha/hora
            services.AddScoped<IDateTimeService, DateTimeService>();

            return services;
        }
    }
}
