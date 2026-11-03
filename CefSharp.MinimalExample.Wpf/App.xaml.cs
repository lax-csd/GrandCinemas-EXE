
using CefSharp;
using GrandCinemasKioskWPF;
using GrandCinemasKioskWPF.Logging;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;

namespace CefSharp.MinimalExample.Wpf
{
    public partial class App : Application
    {
        private ErrorLog ErrorLog = new ErrorLog();

        private string errorLog = string.Empty;

        private string workStationID =
            ConfigurationManager.AppSettings["WorkStationID"].ToString();

        private string CinemaID =
            ConfigurationManager.AppSettings["CinemaID"].ToString();

        private string getMethodBaseAddress =
            ConfigurationManager.AppSettings["ErrorLogBaseURL"].ToString();

        private string baseAddress =
            ConfigurationManager.AppSettings["BaseAddress"].ToString();

        private string AppKill =
            ConfigurationManager.AppSettings["AppKill"].ToString();

        public App()
        {
            AppDomain.CurrentDomain.AssemblyResolve += Resolver;

            InitializeCefSharp();

            Exit += Application_Exit;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void InitializeCefSharp()
        {
            var settings = new CefSettings();

            // Initialize CefSharp.
            Cef.Initialize(settings);
        }

        private static Assembly Resolver(
            object sender,
            ResolveEventArgs args)
        {
            if (args.Name.StartsWith("CefSharp"))
            {
                string path =
                    args.Name.Split(new char[1] { ',' }, 2)[0] + ".dll";

                string path2 = Path.Combine(
                    AppDomain.CurrentDomain.SetupInformation.ApplicationBase,
                    Environment.Is64BitProcess ? "x64" : "x86",
                    path
                );

                return File.Exists(path2)
                    ? Assembly.LoadFile(path2)
                    : null;
            }

            return null;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (AppKill.ToLower() == "yes")
            {
                KillExplorer();
            }
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            if (AppKill.ToLower() == "yes")
            {
                StartExplorer();
            }
        }

        private void KillExplorer()
        {
            try
            {
                ProcessStartInfo processStartInfo =
                    new ProcessStartInfo("taskkill", "/F /IM explorer.exe");

                processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;

                Process process = new Process();
                process.StartInfo = processStartInfo;
                process.Start();
                process.WaitForExit();
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorLogMesaage(
                    "App.xaml.cs",
                    "KillExplorer Method: Failure: ",
                    ex.Message
                );

                errorLog =
                    "App.xaml.cs KillExplorer Method: Failure: " + ex.Message;

                WriteLogToServer(errorLog);
            }
        }

        private void WriteLogToServer(string errorLog)
        {
            try
            {
                string requestUriString =
                    getMethodBaseAddress +
                    "WriteErrorLog?WorkStationID='" +
                    workStationID +
                    "'&ErrorLog='" +
                    errorLog +
                    "'";

                HttpWebRequest httpWebRequest =
                    (HttpWebRequest)WebRequest.Create(requestUriString);

                httpWebRequest.Method = "GET";

                using (HttpWebResponse httpWebResponse =
                    (HttpWebResponse)httpWebRequest.GetResponse())
                using (StreamReader streamReader =
                    new StreamReader(httpWebResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorLogMesaage(
                    "App.xaml.cs",
                    "WriteLogToServer",
                    ex.Message
                );
            }
        }

        private void StartExplorer()
        {
            try
            {
                string fileName = string.Format(
                    "{0}\\{1}",
                    Environment.GetEnvironmentVariable("WINDIR"),
                    "explorer.exe"
                );

                Process process = new Process();

                process.StartInfo.FileName = fileName;
                process.StartInfo.UseShellExecute = true;

                process.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorLogMesaage(
                    "App.xaml.cs",
                    "StartExplorer Method: Failure: ",
                    ex.Message
                );

                errorLog =
                    "App.xaml.cs StartExplorer Method: Failure: " + ex.Message;

                WriteLogToServer(errorLog);
            }
        }
    }
}
