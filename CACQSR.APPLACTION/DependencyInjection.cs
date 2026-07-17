using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CACQSR.APPLACTION
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddMediatR(
                opt =>
                {
                    opt.RegisterServicesFromAssembly(assembly);
                    opt.AddOpenBehavior(typeof(ValidationBehavior<,>));
                }
            );
            services.AddValidatorsFromAssembly(assembly);
            return services;
        }

    }
}