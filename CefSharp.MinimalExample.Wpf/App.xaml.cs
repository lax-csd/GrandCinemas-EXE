
using CefSharp;
using CefSharp.Wpf;
using GrandCinemasKioskWPF;
using GrandCinemasKioskWPF.Logging;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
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
            InitializeCefSharp();

            Exit += Application_Exit;
        }

        // The x64 build deploys the CefSharp assemblies and CEF runtime next to the exe,
        // so the old AnyCPU x86/x64 AssemblyResolve hook is no longer needed.
        // Cef.Shutdown runs automatically on exit (CefSharpSettings.ShutdownOnExit).
        private void InitializeCefSharp()
        {
            var settings = new CefSettings();

            // Initialize CefSharp.
            if (!Cef.Initialize(settings))
            {
                ErrorLog.ErrorLogMesaage(
                    "App.xaml.cs",
                    "InitializeCefSharp Method: Failure: ",
                    "Cef.Initialize returned false"
                );
            }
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
