using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Configuration;
using System;
using System.IO;
using System.Reflection;

namespace WebUIFramework.Reporting
{
    /// <summary>
    /// This class generates report.
    /// </summary>
    public static class ExtentManager
    {
        private static readonly Lazy<ExtentReports> _lazy = new Lazy<ExtentReports>(() => new ExtentReports(), true);

        public static ExtentReports Instance
        { get { return _lazy.Value; } }

        static ExtentManager()
        {
            // var threadName = ThreadContext.Properties["CurrentThreadName"].ToString();
            var fileName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var htmlReporter = new ExtentHtmlReporter(fileName + "\\TestAutomationReport_.html");

            //Configuration
            htmlReporter.Config.DocumentTitle = "Regression Tests";
            htmlReporter.Config.ReportName = "Regression Tests Report";
            htmlReporter.Config.Theme = Theme.Standard;

            Instance.AttachReporter(htmlReporter);
        }
    }
}