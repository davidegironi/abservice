#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

#if NETFRAMEWORK
using System.ServiceProcess;
#else
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
#endif

namespace AB.Service
{
#if NETFRAMEWORK
    public class ABServiceBase : ServiceBase
#else
    public class ABServiceBase : BackgroundService
#endif
    {
        private ABServiceManager _serviceManager = null;

        /// <summary>
        /// get or set the Service Manager
        /// </summary>
        public ABServiceManager ServiceManager
        {
            get { return _serviceManager; }
            set { _serviceManager = value; }
        }

        /// <summary>
        /// call the ServiceBase OnStart method
        /// </summary>
        public void RunStart()
        {
#if NETFRAMEWORK
            OnStart(null);
#else
            StartAsync(CancellationToken.None).Wait();
#endif
        }

        /// <summary>
        /// call the ServiceBase OnStop method
        /// </summary>
        public void RunStop()
        {
#if NETFRAMEWORK
            OnStart(null);
#else
            StopAsync(CancellationToken.None).Wait();
#endif
        }

        /// <summary>
        /// wrapper for ServiceManager RunNow
        /// </summary>
        /// <returns></returns>
        public bool RunNow()
        {
            return _serviceManager.RunNow();
        }

#if !NETFRAMEWORK
        public ABServiceBase()
        {
            ServiceName = GetType().Assembly.GetName().Name;
        }

        /// <summary>
        /// gets or sets the service name used when installing the service.
        /// </summary>
        public string ServiceName { get; set; }
#endif

        /// <summary>
        /// wrapper for ServiceManager GetServiceStatus
        /// </summary>
        /// <returns></returns>
        public ABServiceManager.ServiceStatus GetServiceStatus()
        {
            return _serviceManager.GetServiceStatus();
        }

        /// <summary>
        /// wrapper for ServiceManager GetServiceStatusToString
        /// </summary>
        /// <returns></returns>
        public string GetServiceStatusToString()
        {
            return _serviceManager.GetServiceStatusToString();
        }

        /// <summary>
        /// wrapper for ServiceManager GetActionStatus
        /// </summary>
        /// <returns></returns>
        public ABServiceManager.ActionStatus GetActionStatus()
        {
            return _serviceManager.GetActionStatus();
        }

#if NETFRAMEWORK
        /// <summary>
        /// implements OnStart ServiceBase
        /// </summary>
        /// <param name="args"></param>
        protected override void OnStart(string[] args)
        {
            _serviceManager.SetServiceStatus(ABServiceManager.ServiceStatus.Start);
        }

        /// <summary>
        /// implements OnStop ServiceBase
        /// </summary>
        protected override void OnStop()
        {
            _serviceManager.SetServiceStatus(ABServiceManager.ServiceStatus.Stop);
        }

        /// <summary>
        /// implements OnCustomCommand ServiceBase
        /// </summary>
        /// <param name="command"></param>
        protected override void OnCustomCommand(int command)
        {
            base.OnCustomCommand(command);

            if (command == ABServiceManager.SoftStop)
            {
                OnStop();

                while (_serviceManager.GetActionStatus() == ABServiceManager.ActionStatus.Running) { }
                ;
                this.Stop();
            }
        }
#else
        /// <summary>
        /// implements StartAsync BackgroundService
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _serviceManager.SetServiceStatus(ABServiceManager.ServiceStatus.Start);
            return base.StartAsync(cancellationToken);
        }

        /// <summary>
        /// implements StopAsync BackgroundService
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _serviceManager.SetServiceStatus(ABServiceManager.ServiceStatus.Stop);
            return base.StopAsync(cancellationToken);
        }

        /// <summary>
        /// implements ExecuteAsync BackgroundService
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _serviceManager.SetServiceStatus(ABServiceManager.ServiceStatus.Start);

            // keep the service running until cancellation is requested
            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            { }
            finally
            {
                _serviceManager.SetServiceStatus(ABServiceManager.ServiceStatus.Stop);
            }
        }
#endif

    }
}
