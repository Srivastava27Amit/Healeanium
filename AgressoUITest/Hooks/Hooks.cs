using AgressoUITest.Config;
using AgressoUITest.Modules;
using AgressoUITest.Pages;
using AgressoUITest.SQLQuery;
using AgressoUITest.TestData;
using BoDi;
using log4net;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using TechTalk.SpecFlow;
using WebUIFramework;
using WebUIFramework.BrowserUtil;
using WebUIFramework.Drivers;
using WebUIFramework.Reporting;
using WebUIFramework.Utils;
using static System.Net.WebRequestMethods;

namespace AgressoUITest
{
    [Binding]
    public sealed class HooksModified
    {
        public readonly IObjectContainer _objectContainer;
        public readonly ScreenshotProvider screenshotProvider;
        public DriverManager _driverManager;
        public FileUtils _fileUtils;
        public Browser browser;
        public ScenarioContext context;
        public FeatureContext featureContext;
        public IWebDriver webDriver;

        public HooksModified(IObjectContainer objectContainer, ScenarioContext context, FeatureContext featureContext, ScreenshotProvider screenshotProvider, FileUtils fileUtils, DriverManager driverManager)
        {
            _objectContainer = objectContainer;
            this.context = context;
            this.featureContext = featureContext;
            this.screenshotProvider = screenshotProvider;
            this._fileUtils = fileUtils;
            _driverManager = driverManager;
        }

        /// <summary>
        /// Run after the entire test run
        /// (Similar to AssemblyCleanup in MSTest)
        /// </summary>
        [AfterTestRun]
        public static void AfterTestRun()
        {
            BDDTestReporting.SaveReport();
            if (ApplicationConfiguration.RunOnBrowserStack)
                BrowserStackLocal.Stop();
            //ActivateAndDeactivateJob(false);
        }

        /// <summary>
        /// Run before executing each feature
        /// </summary>
        [BeforeFeature]
        public static void BeforeFeature(FeatureContext FeatureContext)
        {
            var featureTitle = FeatureContext.FeatureInfo.Title;
            BDDTestReporting.CreateFeature(featureTitle);
        }

        /// <summary>
        /// Run before the entire test run
        /// </summary>
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            ProcessUtils.KillBrowser(ApplicationConfiguration.Browser);
            //ActivateAndDeactivateJob();
            var threadName = Thread.CurrentThread.Name;
            ThreadContext.Properties["CurrentThreadName"] = threadName;
            if (ApplicationConfiguration.RunOnBrowserStack)
            {
                BrowserStackLocal.Stop();
                BrowserStackLocal.Start(ApplicationConfiguration.BrowserStackKey);
            }
            ProcessUtils.KillBrowser(ApplicationConfiguration.Browser);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                // 1) If you’re running through Healenium, capture the session id and attach report links
                if (ApplicationConfiguration.RunWithHealenium)
                {
                    // 1) Resolve sessionId for this run
                    string sid = null;
                    if (context.TryGetValue("HLM_SESSION_ID", out var obj) && obj is string sidValue && !string.IsNullOrWhiteSpace(sidValue))
                        sid = sidValue;
                    else if (webDriver is RemoteWebDriver rd)
                        sid = rd.SessionId?.ToString();

                    if (!string.IsNullOrWhiteSpace(sid))
                    {
                        string backendUrl = (ApplicationConfiguration.HealeniumBackendUrl ?? "http://localhost:7878").TrimEnd('/');
                        string gridUi = (ApplicationConfiguration.HealeniumSeleniumGridUi ?? "http://localhost:4444").TrimEnd('/');

                        // Artifact links (unchanged)
                        BDDTestReporting.AddArtifactLinks(
                            ("Healenium Healing Report", $"{backendUrl}/healenium/report/{sid}"),
                            ("Selenium Grid Sessions", $"{gridUi}/ui/index.html#/sessions/{sid}")
                        );

                        // 2) Fetch healing data for this session
                        var apiUrl = $"{backendUrl}/healenium/report/data/{sid}";
                        try
                        {
                            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                            http.DefaultRequestHeaders.Accept.ParseAdd("application/json");

                            var json = http.GetStringAsync(apiUrl).GetAwaiter().GetResult();
                            if (string.IsNullOrWhiteSpace(json))
                            {
                                BDDTestReporting.AddNote($"Healenium: no data from {apiUrl}");
                            }
                            else
                            {
                                using var doc = System.Text.Json.JsonDocument.Parse(json);
                                if (doc.RootElement.TryGetProperty("data", out var dataArr) &&
                                    dataArr.ValueKind == System.Text.Json.JsonValueKind.Array &&
                                    dataArr.GetArrayLength() > 0)
                                {
                                    int count = 0;
                                    foreach (var rec in dataArr.EnumerateArray())
                                    {
                                        string failedType = rec.GetProperty("failedLocatorType").GetString();
                                        string failedValue = rec.GetProperty("failedLocatorValue").GetString();
                                        string healedType = rec.GetProperty("healedLocatorType").GetString();
                                        string healedValue = rec.GetProperty("healedLocatorValue").GetString();

                                        // score can be "0.616" (string) or 0.616 (number) across versions
                                        string scoreText;
                                        if (rec.TryGetProperty("score", out var sEl))
                                        {
                                            if (sEl.ValueKind == System.Text.Json.JsonValueKind.Number)
                                                scoreText = sEl.GetDouble().ToString("0.000");
                                            else
                                                scoreText = double.TryParse(sEl.GetString(), out var d) ? d.ToString("0.000") : sEl.GetString();
                                        }
                                        else scoreText = "-";

                                        string failed = $"{failedType} - {failedValue}";
                                        string healed = $"{healedType} - {healedValue}";

                                        // Screenshot: JSON gives relative path; build absolute link if present
                                        string shot = null;
                                        if (rec.TryGetProperty("screenShotPath", out var shotEl) &&
                                            shotEl.ValueKind == System.Text.Json.JsonValueKind.String)
                                        {
                                            var rel = shotEl.GetString(); // e.g. /screenshots/<uid>/screenshot_xxx.png
                                            if (!string.IsNullOrWhiteSpace(rel))
                                                shot = $"{backendUrl}{(rel.StartsWith("/") ? "" : "/")}{rel}";
                                        }

                                        // Log one clear line per healing event
                                        var line = $"Healenium → Failed: *{failed}*, Healed: *{healed}*, Score: {scoreText}";
                                        if (!string.IsNullOrEmpty(shot)) line += $" | <a href=\"{shot}\" target=\"_blank\">Screenshot</a>";
                                        BDDTestReporting.AddNote(line);
                                        count++;
                                    }

                                    BDDTestReporting.AddNote($"Healenium: {count} healing event(s) logged for session {sid}.");
                                }
                                else
                                {
                                    BDDTestReporting.AddNote($"Healenium: no healing records in response for session {sid}.");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            BDDTestReporting.AddNote($"Healenium: error fetching/parsing {apiUrl} → {ex.Message}");
                        }
                    }
                    else
                    {
                        BDDTestReporting.AddNote("Healenium: no session id available in AfterScenario.");
                    }
                }

                if (context.TestError != null)
                    SetExecutionStatusOnBrowserStack("failed", webDriver);
                else
                    SetExecutionStatusOnBrowserStack("passed", webDriver);
            }

            finally

            {
                try { webDriver?.Quit(); } catch { }
                _objectContainer.Dispose();
            }
        }


        //[AfterScenario]
        //public void AfterScenario()
        //{
        //    if (context.TestError != null)
        //    { SetExecutionStatusOnBrowserStack("failed", webDriver); }
        //    else
        //    { SetExecutionStatusOnBrowserStack("passed", webDriver); }
        //    webDriver.Quit();

        //    _objectContainer.Dispose();
        //}

        /// <summary>
        /// Run after executing each scenario step
        /// </summary>
        [AfterStep]
        public void AfterStep(FeatureContext FeatureContext)

        {
            var stepType = context.StepContext.StepInfo.StepDefinitionType.ToString();
            var stepName = context.StepContext.StepInfo.Text;
            string outputDirectory = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "ScreenShots") + "\\" + DateTime.Now.ToString("ddMMMMyyyy") + "\\" + featureContext.FeatureInfo.Title;
            string filePath = outputDirectory + "\\" + context.ScenarioInfo.Title + DateTime.Now.ToString("ddMMMyyyyhhmmss)") + Environment.GetEnvironmentVariable("Test_Browser") + ".png";
            screenshotProvider.CaptureScreenshot(webDriver, outputDirectory, filePath);

            if (context.TestError != null)
            {
                BDDTestReporting.AddStep(stepType, stepName, TestStatus.Failed, context.TestError, filePath);
            }
            else
            {
                BDDTestReporting.AddStep(stepType, stepName, TestStatus.Passed, errorScreenshotPath: filePath);
            }
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            if (ApplicationConfiguration.RunOnBrowserStack)
            {
                webDriver = _driverManager.CreateWebDriverOnBrowserStack(ApplicationConfiguration.Browser, ApplicationConfiguration.BrowserStackUser, ApplicationConfiguration.BrowserStackKey, context.ScenarioInfo.Title);
            }

            else if (ApplicationConfiguration.RunWithHealenium)
            {


                var options = new ChromeOptions();

                options.AddArgument("--no-sandbox");
                //options.AddArgument("--disable-dev-shm-usage");
                options.AddAdditionalOption("healenium:enabled", true);
                //options.AddAdditionalOption("se:downloadsEnabled", true);
                //options.AddAdditionalOption("se:vncEnabled", true);
                //options.AddAdditionalOption("se:noVncPort", 7900);

                //ICapabilities capability = options.ToCapabilities();

                //options.BrowserVersion = "latest";
                //options.PlatformName = "ANY";
                //options.AddAdditionalOption("se:options", new Dictionary<string, object> { ["w3c"] = true });

                //webDriver = new RemoteWebDriver(
                //    new Uri(ApplicationConfiguration.HealeniumProxyUrl ?? "http://localhost:8085"), options.ToCapabilities());

                webDriver = new RemoteWebDriver(
    new Uri(ApplicationConfiguration.HealeniumProxyUrl ?? "http://localhost:8085/wd/hub"),
    options);

                //            webDriver = new RemoteWebDriver(
                //new Uri(ApplicationConfiguration.HealeniumProxyUrl ?? "http://localhost:8085"),
                //options);
                webDriver.Manage().Timeouts().PageLoad.Add(System.TimeSpan.FromSeconds(30));

                var sid = ((RemoteWebDriver)webDriver).SessionId?.ToString();
                if (!string.IsNullOrWhiteSpace(sid))
                {
                    context["HLM_SESSION_ID"] = sid;
                }

                try
                {
                    webDriver.Navigate().GoToUrl(ApplicationConfiguration.BaseUrl);

                    ((ITakesScreenshot)webDriver).GetScreenshot()
                        .SaveAsFile("healenium_startup.png", ScreenshotImageFormat.Png);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Healenium startup failed: " + ex.Message);
                }
            }
            //}
            else
            {
                try { webDriver = _driverManager.GetDriver(ApplicationConfiguration.Browser); }
                catch { webDriver = _driverManager.GetDriver(ApplicationConfiguration.Browser); }
            }

            if (webDriver.Url != ApplicationConfiguration.BaseUrl)
            {
                try { webDriver.Url = ApplicationConfiguration.BaseUrl; }
                catch
                {
                    webDriver.Quit();
                    webDriver = _driverManager.GetDriver(ApplicationConfiguration.Browser);
                    webDriver.Url = ApplicationConfiguration.BaseUrl;
                }
            }

            browser = new Browser(webDriver);
            _objectContainer.RegisterInstanceAs(webDriver);
            BDDTestReporting.AddScenario(context.ScenarioInfo.Title, GetCategories(featureContext));
        }

        /// <summary>
        /// Run before executing each scenario step
        /// </summary>
        [BeforeStep]
        public void BeforeStep()
        {
        }

        private void SetExecutionStatusOnBrowserStack(string status, IWebDriver webDriver)
        {
            if (ApplicationConfiguration.RunOnBrowserStack)
            {
                try
                {
                    switch (status.ToLower())
                    {
                        case "passed":
                            ((IJavaScriptExecutor)webDriver).ExecuteScript("browserstack_executor: {\"action\": \"setSessionStatus\", \"arguments\": {\"status\":\"passed\", \"reason\": \" Expected results matched \"}}");
                            break;

                        case "failed":
                            ((IJavaScriptExecutor)webDriver).ExecuteScript("browserstack_executor: {\"action\": \"setSessionStatus\", \"arguments\": {\"status\":\"failed\", \"reason\": \" Expected results not matched or error occured \"}}");
                            break;
                    }
                }
                catch { /*Nothing to do */}
            }
        }

        private static void ActivateAndDeactivateJob(bool isAutomationJobActivate = true)
        {
            var driver = DriverManager.Driver(ApplicationConfiguration.Browser);
            driver.Url = ApplicationConfiguration.BaseUrl;
            new Pages.PageFactory(driver).CommonPage.Login(ConfigManager.GetConfiguration("applicationUserName"));
            var _requisitionEntryData = new RequisitionEntryData().RequisitionEntryModel(ApplicationConfiguration.Client);
            if (isAutomationJobActivate)
                new CommonModule(new Pages.PageFactory(driver)).ActivateAutomationJobAndDeactivateOriginalJobPO(_requisitionEntryData);
            else
                new CommonModule(new Pages.PageFactory(driver)).ActivateOriginalJobAndDeactivateAutomationJobPO(_requisitionEntryData);
            driver.Quit();
        }

        private string GetCategories(FeatureContext FeatureContext)
        {
            string category = string.Empty;

            var tags = FeatureContext.FeatureInfo.Tags;
            foreach (var tag in tags)
            {
                if (tag.ToLower().StartsWith("category"))
                {
                    if (category.Length == 0)
                    {
                        category = tag.Substring(9);
                    }
                    else
                    {
                        category = tag + "," + category;
                    }
                }
            }

            tags = context.ScenarioInfo.Tags;
            foreach (var tag in tags)
            {
                if (category.Length == 0)
                {
                    category = tag;
                }
                else
                {
                    category = tag + "," + category;
                }
            }

            return category;
        }
    }
}