using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Mvc;
using Microsoft.Extensions.DependencyInjection;
using RFC_Student_Portal.Controllers;
using RFC_Student_Portal.Services;

namespace RFC_Student_Portal.App_Start
{
    /// <summary>
    /// Registers MVC dependencies with the application dependency resolver.
    /// </summary>
    public static class DependencyConfig
    {
        /// <summary>
        /// Registers application dependencies.
        /// </summary>
        public static void RegisterDependencies()
        {
            var services = new ServiceCollection();

            services.AddTransient<ExamScheduleController>();
            services.AddHttpClient<IExamScheduleApiClient, ExamScheduleApiClient>(client =>
            {
                var apiBaseUrl = ConfigurationManager.AppSettings["ExamScheduleApiBaseUrl"];
                if (string.IsNullOrWhiteSpace(apiBaseUrl))
                {
                    throw new InvalidOperationException("AppSetting 'ExamScheduleApiBaseUrl' is not configured.");
                }

                client.BaseAddress = new Uri(apiBaseUrl, UriKind.Absolute);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            DependencyResolver.SetResolver(new ServiceProviderDependencyResolver(services.BuildServiceProvider()));
        }

        private sealed class ServiceProviderDependencyResolver : IDependencyResolver
        {
            private readonly IServiceProvider _serviceProvider;

            public ServiceProviderDependencyResolver(IServiceProvider serviceProvider)
            {
                _serviceProvider = serviceProvider;
            }

            public object GetService(Type serviceType)
            {
                return _serviceProvider.GetService(serviceType);
            }

            public IEnumerable<object> GetServices(Type serviceType)
            {
                return _serviceProvider.GetServices(serviceType);
            }
        }
    }
}
