#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace AB.Service
{
    public static class ABServiceConsole
    {
        [DllImport("kernel32")]
        static extern bool AllocConsole();

        /// <summary>
        /// Run the Console Application
        /// </summary>
        /// <param name="args"></param>
        /// <param name="serviceLocation"></param>
        /// <param name="serviceBase"></param>
        public static void ConsoleApp(string[] args, string serviceLocation, ABServiceBase serviceBase)
        {
            if (System.Environment.UserInteractive)
            {
                //autoinstaller and console debug service
                if (args.Length > 0)
                {
                    //run this service in console mode
                    AllocConsole();
                    Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
                    Console.SetError(new StreamWriter(Console.OpenStandardError()) { AutoFlush = true });

                    switch (args[0])
                    {
                        case "--install":
                            //auto-install service
                            serviceBase.ServiceManager.ServiceEnabled = false;
#if NETFRAMEWORK
                            try
                            {
                                System.Configuration.Install.ManagedInstallerClass.InstallHelper(new string[] { serviceLocation });
                            }
                            catch { }
#else
                            RunScCommand($"create \"{serviceBase.ServiceName}\" binPath= \"{serviceLocation}\" start= auto", serviceLocation);
#endif
                            break;
                        case "--uninstall":
                            //aute-remove service
                            serviceBase.ServiceManager.ServiceEnabled = false;
#if NETFRAMEWORK
                            try
                            {
                                System.Configuration.Install.ManagedInstallerClass.InstallHelper(new string[] { "/u", serviceLocation });
                            }
                            catch { }
#else
                            RunScCommand($"delete \"{serviceBase.ServiceName}\"", serviceLocation);
#endif
                            break;
                        case "--run":
                            //run this service in console mode

                            //start service
                            serviceBase.RunStart();

                            Console.WriteLine("Press CTRL+C to Stop Service Console Mode.");
                            using (var stopEvent = new ManualResetEventSlim(false))
                            {
                                ConsoleCancelEventHandler cancelHandler = (sender, e) =>
                                {
                                    e.Cancel = true;
                                    stopEvent.Set();
                                    Console.WriteLine("Stopping Service Console Mode...");
                                };
                                Console.CancelKeyPress += cancelHandler;
                                try
                                {
                                    while (!stopEvent.IsSet)
                                    {
                                        Console.WriteLine("Service Status: " + serviceBase.GetServiceStatusToString());
                                        stopEvent.Wait(TimeSpan.FromSeconds(10));
                                    }
                                }
                                finally
                                {
                                    Console.CancelKeyPress -= cancelHandler;
                                }
                            }

                            //stop service
                            serviceBase.RunStop();
                            break;
                    }
                }

                Environment.Exit(0);
            }
        }

#if NETFRAMEWORK
#else
        /// <summary>
        /// Run the SC command to manage Windows services
        /// </summary>
        /// <param name="arguments"></param>
        /// <param name="serviceLocation"></param>
        private static void RunScCommand(string arguments, string serviceLocation)
        {
            string logPath = Path.ChangeExtension(serviceLocation, ".InstallLog");
            string log = DateTime.Now.ToString("O") + " sc.exe " + arguments + Environment.NewLine;

            try
            {
                System.Diagnostics.ProcessStartInfo processStartInfo = new System.Diagnostics.ProcessStartInfo("sc.exe", arguments)
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                //run the sc.exe command and capture output and error
                using (System.Diagnostics.Process process = System.Diagnostics.Process.Start(processStartInfo))
                {
                    if (process == null)
                        throw new InvalidOperationException("Could not start sc.exe.");

                    Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
                    Task<string> standardError = process.StandardError.ReadToEndAsync();
                    process.WaitForExit();

                    string output = standardOutput.GetAwaiter().GetResult();
                    string error = standardError.GetAwaiter().GetResult();
                    Console.WriteLine(output);
                    Console.WriteLine(error);
                    Console.WriteLine("sc.exe exit code: " + process.ExitCode);
                    log += output + error + "sc.exe exit code: " + process.ExitCode + Environment.NewLine;
                }
            }
            catch (Exception ex)
            {
                log += ex + Environment.NewLine;
                Console.Error.WriteLine(ex);
            }

            try
            {
                File.AppendAllText(logPath, log + Environment.NewLine);
                Console.WriteLine("Install log: " + logPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Could not write install log to " + logPath + ": " + ex.Message);
            }
        }
#endif

    }
}
