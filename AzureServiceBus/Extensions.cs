using Azure.Identity;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Play.Common.Settings;
using System;
using System.Reflection;

namespace Play.Common.Messaging
{
    public static partial class Extensions
    {
        public static IServiceCollection AddMassTransitWithAzureServiceBus(
            this IServiceCollection services,
            Action<IRetryConfigurator> configureRetries = null)
        {
            services.AddMassTransit(configure =>
            {
                configure.AddConsumers(Assembly.GetEntryAssembly());
                configure.UsingAzureServiceBus((context, cfg) =>
                {
                    ConfigureAzureServiceBus(context, cfg, configureRetries);
                });
            });

            return services;
        }

        private static void ConfigureAzureServiceBus(
              IBusRegistrationContext context,
              IServiceBusBusFactoryConfigurator cfg,
              Action<IRetryConfigurator> configureRetries)
        {
            var configuration = context.GetRequiredService<IConfiguration>();
            var serviceSettings = configuration.GetSection(nameof(ServiceSettings)).Get<ServiceSettings>();
            var busSettings = configuration.GetSection(nameof(ServiceBusSettings)).Get<ServiceBusSettings>();
            var massTransitSettings = configuration.GetSection(nameof(MassTransitSettings)).Get<MassTransitSettings>();

            // Host
            cfg.Host(busSettings.FullyQualifiedNamespace, h =>
            {
                h.TokenCredential = new DefaultAzureCredential();
            });

            // Endpoint naming
            cfg.ConfigureEndpoints(
                context,
                new KebabCaseEndpointNameFormatter(serviceSettings.ServiceName, false)
            );

            // Default retry policy if none provided
            if (configureRetries == null)
            {
                configureRetries = retry =>
                    retry.Interval(
                        massTransitSettings.Retries,
                        TimeSpan.FromSeconds(massTransitSettings.TimeIntervalInSeconds)
                    );
            }

            // Force the single-argument overload (fixes your compiler error)
            cfg.UseMessageRetry(r => configureRetries(r));
        }
    }
}