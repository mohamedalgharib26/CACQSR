using CACQSR.APPLACTION.Interfaces;
using CACQSR.INFRASTUCTURE.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CACQSR.INFRASTUCTURE
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var constr = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(op => op.UseSqlite(constr));

            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

            return services;
        }
    }
}