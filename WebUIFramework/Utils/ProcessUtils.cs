using System;
using System.Diagnostics;
using System.Linq;
using WebUIFramework.WaitHandler;

namespace WebUIFramework.Utils
{
    /// <summary>
    /// Works with different processes.
    /// </summary>
    public static class ProcessUtils
    {
        /// <summary>
        /// Gets processes of the current session by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns></returns>
        public static Process[] GetCurrentSessionProcessesByName(string name)
        {
            var currentSessionId = Process.GetCurrentProcess().SessionId;
            return Process.GetProcessesByName(name).Where(x => x.SessionId == currentSessionId).ToArray();
        }

        /// <summary>
        /// Kill the process
        /// </summary>
        public static void KillProcesses(string processName)
        {
            System.Diagnostics.Process[] processes = System.Diagnostics.Process.GetProcessesByName(processName);
            if (processes.Length == 0)
            {
                return;
            }
            foreach (var process in processes)
            {
                try
                {
                    process.Kill();
                }
                catch
                {
                    //do nothing
                }
            }
            WaitForProcessNotRunning(processName);
        }

        /// <summary>
        /// Kill the browser
        /// </summary>
        /// <param name="browserName"> browser session will be terminated </param>
        public static void KillBrowser(string browserName)
        {
            try
            {
                switch (browserName.ToLower())
                {
                    case "edge":
                        ProcessUtils.KillProcesses("msedge.exe");
                        ProcessUtils.KillProcesses("msedge");
                        ProcessUtils.KillProcesses("msedgedriver");
                        ProcessUtils.KillProcesses("msedgedriver.exe");
                        break;

                    case "chrome":
                        ProcessUtils.KillProcesses("chrome");
                        ProcessUtils.KillProcesses("chromedriver");
                        ProcessUtils.KillProcesses("chrome.exe");
                        ProcessUtils.KillProcesses("chromedriver.exe");
                        break;

                    case "firefox":
                        ProcessUtils.KillProcesses("firefox.exe");
                        ProcessUtils.KillProcesses("geckodriver.exe");
                        ProcessUtils.KillProcesses("firefox");
                        ProcessUtils.KillProcesses("geckodriver");
                        break;
                }
            }
            catch { }
        }

        /// <summary>
        /// Waits for process closed. Polling System and gets process by name to track that it is not exists.
        /// As original process.WaitForExit is sometimes not enough
        /// </summary>
        /// <param name="processName">Name of the process.</param>
        public static void WaitForProcessNotRunning(string processName)
        {
            Waiter.SpinWait(
                () => System.Diagnostics.Process.GetProcessesByName(processName).Length == 0, TimeSpan.FromSeconds(10),
                TimeSpan.FromSeconds(1));
        }

        /// <summary>
        /// Waits for process opened. Polling System and gets process by name to track that it is exists
        /// </summary>
        /// <param name="processName">
        /// Name of the process
        /// </param>
        public static void WaitForProcessRunning(string processName)
        {
            Waiter.SpinWaitEnsureSatisfied(
                () => Process.GetProcessesByName(processName).Length > 0, TimeSpan.FromSeconds(30),
                TimeSpan.FromSeconds(1), "The process '" + processName + "' still not running");
        }
    }
}