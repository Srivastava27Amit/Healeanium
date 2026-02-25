using AgressoUITest.Pages;
using NUnit.Framework;
using System.Text.RegularExpressions;
using WebUIFramework.WaitHandler;
using WebUIFramework.Extensions;
using AgressoUITest.Enum;
using WebUIFramework.Utils;
using WebUIFramework.Constants;
using System.IO;
using System;
using AgressoUITest.Config;
using AgressoUITest.UserMessages;
using AgressoUITest.TestData;

namespace AgressoUITest.Modules
{
    public class CommonModule
    {
        private readonly PageFactory _pageFactory;

        public CommonModule(PageFactory pageFactory)
        { _pageFactory = pageFactory; }

         public void ValidateSuccessBody(string message, bool isRegex = false)
        {
            var successMessage = _pageFactory.CommonPage.GetSuccessMessageInPopupWindow();
            if (isRegex)
                MessageRegaxMatch(successMessage);
            Assert.IsTrue(successMessage.Contains(message), "success message " + successMessage + " is not correct :Expected message is " + message);
        }

        public void ValidateErrorMessageInPopUp(string message, bool isRegex = false)
        {
            var errorMessage = _pageFactory.CommonPage.GetErrorMessageInPopupWindow();
            if (isRegex)
                MessageRegaxMatch(errorMessage);
            Assert.IsTrue(errorMessage.Contains(message), "Error message " + errorMessage + " is not correct :Expected message is " + message);
        }

        public void ValidateErrorMessage(string message)
        {
            var errorMessage = _pageFactory.CommonPage.GetErrorMessage();
            Assert.IsTrue(errorMessage.Contains(message), "Error message " + errorMessage + " is not correct :Expected message is " + message);
        }

        public void ValidateError1Messages(string message, string errormessage2 = "")
        {
            var isResult = false;
            var errorMessage = string.Empty;
            foreach (var error in _pageFactory.CommonPage.GetError1Messages())
            {
                errorMessage = error;
                if (string.IsNullOrEmpty(errormessage2))
                { if (error.Contains(message)) { isResult = true; } }
                else
                {
                    if (error.Contains(message) || error.Contains(errormessage2))
                    { isResult = true; }
                }

                Console.Write("error message is {0}", error);
            }
            Assert.IsTrue(isResult, "Error message " + errorMessage + " is not correct :Expected message is " + message);
        }

        public void ValidateErrorMessages(string message, string errormessage2 = "")
        {
            var isResult = false;
            var errorMessage = string.Empty;
            foreach (var error in _pageFactory.CommonPage.GetErrorMessages())
            {
                errorMessage = error;
                if (string.IsNullOrEmpty(errormessage2))
                { if (error.Contains(message)) { isResult = true; } }
                else
                {
                    if (error.Contains(message) || error.Contains(errormessage2))
                    { isResult = true; }
                }

                Console.Write("error message is {0}", error);
            }
            Assert.IsTrue(isResult, "Error message " + errorMessage + " is not correct :Expected message is " + message);
        }

        public void OpenBottomErrorMessages()
        { _pageFactory.CommonPage.openErrorMessage.Click(); }

        public void CloseWindow()
        { _pageFactory.CommonPage.Close(); }

        public void ValueLookUp(string searchValue, Menu task, bool isCheckCloseActivity = false, bool isOpenMenu = true)
        {
            _pageFactory.CommonPage.Close();
            if (isCheckCloseActivity) { _pageFactory.CommonPage.ClosePopup(); }
            OpenModule(task);
            if (isOpenMenu)
            {
                _pageFactory.CommonPage.Open();
            }
            else
            {
                _pageFactory.CommonPage.menuValueLookUpOrFieldHelp.Click();
                _pageFactory.CommonPage.valueLookUp.Click();
            }
            _pageFactory.WorkFlowCommonPage.searchValueFilter.ClearAndEnterText(searchValue);
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.CommonPage.Search();
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (_pageFactory.Browser.Driver.FindWebElements(_pageFactory.WorkFlowCommonPage._searchResult).Count == 0)
                { _pageFactory.CommonPage.Search(); }
                return _pageFactory.Browser.Driver.FindWebElements(_pageFactory.WorkFlowCommonPage._searchResult).Count > 0;
            }
           , "search result is not displayed");
            _pageFactory.WorkFlowCommonPage.searchResult.ClickElement();
        }

        public void OpenModule(Menu menu)
        {
            switch (menu)
            {
                case Menu.Expense:
                    _pageFactory.ExpensePage.OpenExpenseForm();
                    break;

                case Menu.Procurement:
                    _pageFactory.RequisitionsEntryPage.OpenRequisitionEntry();
                    break;

                case Menu.CustomerAndSalesOrder:
                    _pageFactory.SalesOrderPage.OpenSalesOrder();
                    break;

                case Menu.Forms:
                    _pageFactory.BankDetailsPage.OpenBankDetailsExpense();
                    break;
            }
        }

        public bool GetNotification(int noOfTask)
        { return _pageFactory.TaskPage.WaitNotification(noOfTask); }

        public bool WaitUntilTaskCountIsIncreased(WorkFlowSteps task, int noOfTask)
        { return _pageFactory.TaskPage.WaitUntilTaskCountIsIncreased(task.ToStringValue(), noOfTask); }

        public bool WaitUntilTaskIsPresent(Tasks task, string taskNumber = "")
        {
            return _pageFactory.TaskPage.WaitUntilTaskIsPresent(task.ToStringValue() + taskNumber);
        }

        public string AppendDecimalAndZero()
        { return ".00"; }

        private void MessageRegaxMatch(string message)
        {
            string pattern = @"\b\w*[0-9]{8}\w*\b";
            Assert.IsTrue(Regex.IsMatch(message, pattern), "numbers is not found in message");
        }

        public void ValidateProcessStep(WorkFlowSteps WorkFlowSteps)
        {
            var processStep = _pageFactory.WorkFlowCommonPage.GetProcessStep();
            Assert.IsTrue(processStep.Contains(WorkFlowSteps.ToStringValue()), processStep + " Process step is not as expected " + processStep);
        }

        public void SelectTask(string task)
        { _pageFactory.TaskPage.SelectTask(task); }

        public string GetTextOfAnyImageOnMap(MapImages image)
        { return _pageFactory.MapPage.GetTextOfAnyImageOnMap(image); }

        public void SwitchClient(ClientType clientType)
        {
            _pageFactory.UserMenuPage.SwitchClient(clientType);
        }

        public void ValidateClientIsChanged(ClientType clientType)
        {
            _pageFactory.UserMenuPage.ValidateClientIsChanged(clientType);
            ValidateClientInActivityTab(clientType);
        }

        public void ValidateClientInActivityTab(ClientType clientType)
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                _pageFactory.CommonPage.Close();
                _pageFactory.ExpensePage.OpenExpenseForm();
                return _pageFactory.Browser.Driver.FindWebElement(_pageFactory.UserMenuPage.activityTab, 1).Text.Contains(clientType.ToString());
            }
                , " activity tab text is not having the expected client" + clientType.ToString(), Constants.LongWait);
        }

        public void AddDocument()
        {
            _pageFactory.CommonPage.AddDocument();
            _pageFactory.CommonPage.CloseAddDocumentWindow(true);
        }

        public void OpenTask(string approverName, string taskNo, string clientType = "EA", bool isFormApproval = false, string formId = "", bool isCheckCloseActivity = false)
        {
            _pageFactory.CommonPage.LogOut(isCheckCloseActivity, 5);
            _pageFactory.CommonPage.Login(approverName, client: clientType);
            SelectTask(taskNo);
            if (isFormApproval)
            {
                _pageFactory.TaskPage.SelectFormId(formId);
            }
        }

        public bool ApproveTask(string clientType = "EA")
        {
            _pageFactory.CommonPage.ClickOnApprove();
            _pageFactory.CommonPage.Yes();
            var result = _pageFactory.CommonPage.ValidateSuccessBody(Messages.requestIsSuccessfullyApproved);
            _pageFactory.CommonPage.LogOut();
            _pageFactory.CommonPage.Login(ApplicationConfiguration.AppUserName, client: clientType);
            return result;
        }

        public void ActivateAutomationJobAndDeactivateOriginalJobPO(RequisitionEntryData requisitionEntry)
        {
            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO19OriginalJob, JobStatus.Active, JobStatus.Parked);
            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO01OriginalJob, JobStatus.Active, JobStatus.Parked, true);

            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO01AutomationJob, JobStatus.Parked, JobStatus.Active);

            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO19AutomationJob, JobStatus.Parked, JobStatus.Active);
            ActivateBankFormExpenseJob(true);
        }
        public void ActivateBankFormExpenseJob(bool isActivate=false)
        {
            var jobstatus = JobStatus.Active;
            var changeJobStatus = JobStatus.Parked;
            if (isActivate) { jobstatus = JobStatus.Parked; changeJobStatus = JobStatus.Active; } 
            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup("380", jobstatus, changeJobStatus);
        }

        public void ActivateOriginalJobAndDeactivateAutomationJobPO(RequisitionEntryData requisitionEntry)
        {
            _pageFactory.CommonPage.Close();
            _pageFactory.CommonPage.ClosePopup();
            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO19OriginalJob, JobStatus.Parked, JobStatus.Active);
            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO01OriginalJob, JobStatus.Parked, JobStatus.Active, true);

            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO01AutomationJob, JobStatus.Active, JobStatus.Parked);

            _pageFactory.EventAndReportPage.ActivateOrDeactivateEventSetup(requisitionEntry.PO19AutomationJob, JobStatus.Active, JobStatus.Parked);
            ActivateBankFormExpenseJob(false);
        }
    }
}
