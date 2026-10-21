using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ABServiceTestSerNet
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //BackgroundService[] ServicesToRun;
            //ServicesToRun = new BackgroundService[]
            //{
            //    new BackgroundService()
            //};
            //BackgroundService.Run(ServicesToRun);

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddHostedService<ServiceWorker>();
                });
    }
}
