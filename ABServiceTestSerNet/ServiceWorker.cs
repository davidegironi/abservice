using log4net;
using log4net.Config;
using NCrontab;
using System;
using System.Configuration;
using System.IO;
using System.Threading;

namespace ABServiceTestSerNet
{
    public class ServiceWorker : AB.Service.ABServiceBase
    {
        private log4net.ILog log = null;

        private DateTime nextOccurrence = DateTime.Now;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.AppContext.BaseDirectory);
            XmlConfigurator.Configure(new FileInfo(Path.Combine(System.AppContext.BaseDirectory, "Config.log4net")));
            log = LogManager.GetLogger("MainLogger");

            ServiceManager = new AB.Service.ABServiceManager(1, Do);
        }

        public void Do()
        {
            if (nextOccurrence < DateTime.Now)
            {
                CrontabSchedule c = CrontabSchedule.Parse(ConfigurationManager.AppSettings["CronTab"]);
                nextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddMinutes(1));

                log.Info("starting...");
                log.Info("  doing nothing for 60 seconds");
                Thread.Sleep(60000);
                log.Info("stopping...");
            }
        }
    }
}
