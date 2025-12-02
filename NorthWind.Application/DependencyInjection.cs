using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NorthWind.Application.Common.Behaviors;
using NorthWind.Application.Common.Interfaces;
using NorthWind.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddMediatR(assembly);


            foreach (var scanResult in AssemblyScanner.FindValidatorsInAssembly(assembly))
            {
                services.AddTransient(scanResult.InterfaceType, scanResult.ValidatorType);
            }

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddAutoMapper(assembly);

            // Service layer
            services.AddScoped<ICustomerService, CustomerService>();

            return services;
        }
    }
}
