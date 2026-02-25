using AgressoUITest.Enum;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Xml.Linq;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;
using static System.Net.Mime.MediaTypeNames;

namespace AgressoUITest.Pages
{
    public class MapPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly string _taskIsNotComplete = "#facf4b";
        private readonly string _taskComplete = "#afd189";
        private readonly string _outerHtml = "outerHTML";
        private readonly string _rectToText = " + image + rect + text";
        private string _text = " + rect + text";
        private By _image = By.CssSelector("svg > image");
        private By _mapText = By.CssSelector("svg > text");

        private By _rectangle = By.CssSelector(".draw2d_shape_basic_Rectangle");
        private By _mapFrame = By.CssSelector("iframe[src*='showmenu']");
        private By _parentContainer = By.CssSelector("iframe[src*='Default']");
        private By _parentFrame = By.TagName("frame");
        private By _childFrame = By.TagName("iframe");
        private By _refreshMap = By.CssSelector("tr[class*='MarkRow']");
        #endregion
        #region[Constructor]

        public MapPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
        }

        #endregion

        public bool ValidateTask(MapImages mapImages, int timeOut = Constants.DefaultWait)
        {
            var imageIsFound = false;
            var isResult = Waiter.SpinWait(() =>
            {
                _webDriver.WaitForElementDisplayed(_image);
                var ele = _webDriver.FindWebElements(_image, 10);
                foreach (var el in ele)
                {
                    if (el.GetAttribute(_outerHtml).Contains(mapImages.ToStringValue()))
                    {
                        var locator = el.GetLocator();
                        el.ScrollToElement();
                        imageIsFound = true;
                        break;
                    }
                }
                return imageIsFound == true;
            }, TimeSpan.FromSeconds(timeOut));
            return imageIsFound;
        }

        public void ValidateApprovalState(out string approverName)
        {
            string nameofApprover = string.Empty;
            bool nameofApproval = false;
            SwitchToMapFrame();

            var isResult = ValidateTask(MapImages.Active);

            if (!isResult)
            {
                Console.WriteLine("Again try to get the approval name,we try again sometime active image does not come");
                isResult = Waiter.SpinWait(() =>
               {
                   SwitchToMapFrame();
                   _webDriver.WaitForElementDisplayed(_image);
                   SwitchToMapFrame();
                   var ele = _webDriver.FindWebElements(_image, 10);
                   Console.WriteLine("trying to get the approval name");
                   foreach (var el in ele)
                   {
                       if (el.GetAttribute(_outerHtml).Contains(MapImages.Active.ToStringValue()))
                       {
                           var locator = el.GetLocator();
                           el.ScrollToElement();
                           nameofApproval = true;
                           break;
                       }
                   }
                   SwitchToContainerFrame();
                   _webDriver.FindWebElement(_refreshMap, 3).ClickElement();
                   SwitchToMapFrame();
                   return nameofApproval == true;
               }

              , TimeSpan.FromSeconds(Constants.FiveMinWait), TimeSpan.FromSeconds(4));
            }
            Assert.IsTrue(isResult, "Approval task is not selected on map");
            approverName = GetApprover();
        }

        public void ValidateApprovalStateIsFinished()
        {
            SwitchToMapFrame();
            var isResult = ValidateTask(MapImages.Finished, timeOut: Constants.LongWait);
            Assert.IsTrue(isResult, "Approval task is not finished");
        }

        public string GetApprover()
        {
            string approverName = string.Empty;
            var isDisplay = false;
            SwitchToMapFrame();
            Waiter.SpinWait(() =>
            {
                var ele = _webDriver.FindWebElements(_image, 60);
                foreach (var el in ele)
                {
                    if (el.GetAttribute(_outerHtml).Contains(MapImages.Active.ToStringValue()))
                    {
                        var locator = el.GetLocator();
                        el.ScrollToElement();
                        var selector = locator + _text;
                        isDisplay = _webDriver.FindElement(By.CssSelector(selector)).Displayed;
                        approverName = _webDriver.FindElement(By.CssSelector(selector)).Text.Split("(")[_webDriver.FindElement(By.CssSelector(selector)).Text.Split("(").Count() - 1].Replace(")", "");
                        break;
                    }
                }
                return isDisplay == true && (!string.IsNullOrEmpty(approverName) && approverName != " " && approverName != "");
            }, TimeSpan.FromSeconds(60));
            Console.WriteLine("approver Name {0}", approverName);
            return approverName;
        }

        public string GetTextOfAnyImageOnMap(MapImages imageType)
        {
            string text = string.Empty;
            var isDisplay = false;
            SwitchToMapFrame();
            Waiter.SpinWait(() =>
            {
                var ele = _webDriver.FindWebElements(_image, 60);
                foreach (var el in ele)
                {
                    if (el.GetAttribute(_outerHtml).Contains(imageType.ToStringValue()))
                    {
                        var locator = el.GetLocator();
                        el.ScrollToElement();
                        var selector = locator + _text;
                        isDisplay = _webDriver.FindElement(By.CssSelector(selector)).Displayed;
                        text = _webDriver.FindElement(By.CssSelector(selector)).Text;
                        break;
                    }
                }
                return isDisplay == true && (!string.IsNullOrEmpty(text));
            }, TimeSpan.FromSeconds(60));
            Console.WriteLine("Verify the Text on Map {0}", text);
            return text.RemoveSpaces().ToUpper();
        }

        public void ValidateTaskState(WorkFlowSteps workFlowStep, bool isTaskComplete = false)
        {
            bool isTaskPausedOrCompleted = false;
            SwitchToMapFrame();
            Waiter.SpinWait(() =>
            {
                SwitchToMapFrame();
                var rectElements = _webDriver.FindWebElements(_rectangle, 60);

                foreach (var element in rectElements)
                {
                    var locator = element.GetLocator() + _rectToText;
                    if (_webDriver.FindElements(By.CssSelector(locator)).Count > 0)
                    {
                        var textElement = _webDriver.FindElement(By.CssSelector(locator));
                        var ttt = textElement.Text;
                        if (textElement.Text.ToUpper().RemoveSpaces().Contains(workFlowStep.ToStringValue().RemoveSpaces().ToUpper()))
                        {
                            if (isTaskComplete)
                                isTaskPausedOrCompleted = element.GetAttribute(_outerHtml).Contains(_taskComplete);
                            else
                                isTaskPausedOrCompleted = element.GetAttribute(_outerHtml).Contains(_taskIsNotComplete);
                            if (isTaskPausedOrCompleted)
                                break;
                        }
                    }
                }
                return isTaskPausedOrCompleted == true;
            }, TimeSpan.FromSeconds(60));
            Assert.IsTrue(isTaskPausedOrCompleted, workFlowStep.ToString() + "is not completed or paused");
        }

        public void ValidateTaskIsPaused(WorkFlowSteps workFlowStep)
        { ValidateTaskState(workFlowStep); }

        public void ValidateTaskIsCompleted(WorkFlowSteps workFlowStep)
        { ValidateTaskState(workFlowStep, true); }

        public void ValidateAllTaskAreCompletedOnMap()
        {
            SwitchToMapFrame();
            Waiter.SpinWait(() =>
            {
                return _webDriver.FindWebElements(_rectangle, 60).Count > 0;
            }, TimeSpan.FromSeconds(Constants.LongWait));
            var ele = _webDriver.FindWebElements(_rectangle, 60);
            foreach (var el in ele)
            {
                el.ScrollToElement();
                Assert.IsTrue(!el.GetAttribute(_outerHtml).Contains(_taskIsNotComplete), "All tasks on map are not finished");
            }
        }

        public void SwitchToMapFrame()
        {
            _webDriver.SwitchTo().DefaultContent();
            _webDriver.SwitchTo().Frame(_webDriver.FindWebElement(_mapFrame, Constants.LongWait));
            _webDriver.SwitchTo().Frame(_webDriver.FindWebElement(_parentFrame, Constants.DefaultWait));
            _webDriver.SwitchTo().Frame(_webDriver.FindWebElement(_childFrame, Constants.DefaultWait));
        }

        public void SwitchToContainerFrame()
        {
            _webDriver.SwitchTo().DefaultContent();
            _webDriver.SwitchTo().Frame(_webDriver.FindWebElement(_parentContainer, Constants.LongWait));
            _webDriver.SwitchTo().Frame(_webDriver.FindWebElement(_parentFrame, Constants.DefaultWait));
        }
    }
}