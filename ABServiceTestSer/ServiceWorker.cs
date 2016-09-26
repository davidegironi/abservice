using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using NCrontab;

namespace AB.ServiceTest.Service.Test
{
    public class ServiceWorker
    {
        private log4net.ILog log = null;

        private DateTime nextOccurrence = DateTime.Now;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");
        }

        public void Do()
        {
            Console.WriteLine("sec");
            if (nextOccurrence < DateTime.Now || nextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(ConfigurationManager.AppSettings["CronTab"]);
                nextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                log.Info("starting...");
                log.Info("  doing nothing and stopping");
            }
        }

    }
}
