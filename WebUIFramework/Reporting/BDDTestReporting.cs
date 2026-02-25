using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.MarkupUtils;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace WebUIFramework.Reporting
{
    /// <summary>
    /// BDD Test Repoting
    /// </summary>
    public class BDDTestReporting
    {
        [ThreadStatic]
        private static ExtentTest feature;

        [ThreadStatic]
        private static ExtentTest scenario;

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ExtentTest CreateFeature(string featureName)
        {
            feature = ExtentManager.Instance.CreateTest<Feature>(featureName);
            return feature;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ExtentTest AddScenario(string scenarioName, string category = "")
        {
            var model = feature.Model;
            var count = model.NodeContext.All().Count(test => test.Name.ToLower() == scenarioName.ToLower());

            if (count > 0)
            {
                scenarioName = scenarioName + " (Retry : " + count + ")";
            }

            scenario = feature.CreateNode<Scenario>(scenarioName);
            if (!string.IsNullOrEmpty(category))
            {
                var categories = category.Split(',');
                scenario.AssignCategory(categories);
            }

            return scenario;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void AddStep(string stepType, string stepName, TestStatus testStatus, Exception exception = null, string errorScreenshotPath = "")
        {
            ExtentTest step = null;
            if (stepType == "Given")
            {
                step = scenario.CreateNode<Given>(stepName);
            }
            else if (stepType == "And")
            {
                step = scenario.CreateNode<And>(stepName);
            }
            else if (stepType == "When")
            {
                step = scenario.CreateNode<When>(stepName);
            }
            else if (stepType == "Then")
            {
                step = scenario.CreateNode<Then>(stepName);
            }
            if (step != null)
            {
                if (testStatus == TestStatus.Passed)
                {
                    step.Pass("Passed");
                }
                else if (testStatus == TestStatus.Failed)
                {
                    step.Fail("Failed");
                    step.AddScreenCaptureFromPath(errorScreenshotPath);
                    if (exception != null)
                    {
                        var message = exception.Message;
                        var markup = MarkupHelper.CreateCodeBlock(message);

                        step.Fail(markup);
                        step.Fail(exception);
                    }
                }
            }
        }

        /// <summary>
        /// Get Log Status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private Status GetLogStatus(TestStatus status)
        {
            Status logstatus;
            switch (status.ToString())
            {
                case "Failed":
                    logstatus = Status.Fail;
                    break;

                case "Inconclusive":
                    logstatus = Status.Warning;
                    break;

                case "Aborted":
                    logstatus = Status.Warning;
                    break;

                case "Error":
                    logstatus = Status.Error;
                    break;

                case "InProgress":
                    logstatus = Status.Info;
                    break;

                case "Timeout":
                    logstatus = Status.Error;
                    break;

                case "Unknown":
                    logstatus = Status.Error;
                    break;

                case "Passed":
                    logstatus = Status.Pass;
                    break;

                default:
                    throw new Exception("Given UnitTestOutcome Type is not supported : " + status.ToString());
            }
            return logstatus;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void SaveReport()
        {
            try
            {
                ExtentManager.Instance.Flush();
            }
            catch
            {
            }
        }

        /// <summary>
        /// Adds a compact “artifact links” block to current scenario entry.
        /// </summary>
        public static void AddArtifactLinks(params (string label, string url)[] links)
        {
            if (links == null || links.Length == 0 || scenario == null) return;

            var html = "<ul style='margin:0;padding-left:18px'>";
            foreach (var (label, url) in links)
            {
                var safeLabel = System.Net.WebUtility.HtmlEncode(label ?? "Link");
                var safeUrl = System.Net.WebUtility.HtmlEncode(url ?? "#");
                html += $"<li><a href='{safeUrl}' target='_blank'>{safeLabel}</a></li>";
            }
            html += "</ul>";

            var node = scenario.CreateNode<AventStack.ExtentReports.Gherkin.Model.And>("Healenium Artifacts");
            node.Info(html);
        }

        /// <summary>
        /// Adds a small, neutral note to the scenario (for e.g., quick healing summary).
        /// </summary>
        public static void AddNote(string message)
        {
            if (scenario == null || string.IsNullOrWhiteSpace(message)) return;
            scenario.Info(MarkupHelper.CreateCodeBlock(message));
        }

    }

}