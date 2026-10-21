using AB.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Diagnostics;

namespace ABServiceTestSerNet
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //build the host
            using var host = Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton<ServiceWorker>();
                    services.AddHostedService(provider => provider.GetRequiredService<ServiceWorker>());
                })
                .Build();
            // run the service
            if (Environment.UserInteractive)
            {
                using var process = Process.GetCurrentProcess();
                var serviceLocation = process.MainModule.FileName;
                ABServiceConsole.ConsoleApp(args, serviceLocation, host.Services.GetRequiredService<ServiceWorker>());
                return;
            }
            host.Run();
        }
    }
}
