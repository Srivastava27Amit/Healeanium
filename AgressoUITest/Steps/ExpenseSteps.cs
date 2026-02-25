using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.Modules;
using AgressoUITest.Pages;
using AgressoUITest.UserMessages;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TechTalk.SpecFlow;
using WebUIFramework.Utils;

namespace AgressoUITest.Steps
{
    //[Parallelizable]
    [Binding]
    public class ExpenseSteps : BaseStep
    {
        private readonly Module _module;
        private readonly PageFactory _pageFactory;
        public Dictionary<string, string> _expenseData = new Dictionary<string, string>();

        public ExpenseSteps(ScenarioContext scenarioContext, Module module, PageFactory pageFactory) : base(scenarioContext)
        {
            _module = module;
            _pageFactory = pageFactory;
        }

        [When(@"the User creates a new expense '([^']*)'")]
        public void WhenTheUserCreatesANewExpense(string expenseCategory)
        {
            ScenarioContext["TransactionNumber"] = _module.Expense.CreateExpense(out _expenseData, expenseCategory);
            ScenarioContext["ExpenseTestData"] = _expenseData;
        }

        [When(@"the User creates a new expense of '([^']*)' category")]
        public void WhenTheUserCreatesANewExpenseOfCategory(string expenseCategory)
        {
            WhenTheUserCreatesANewExpense(expenseCategory);
        }

        [When(@"the User creates a new expense '([^']*)' in your employment")]
        public void WhenTheUserCreatesANewExpenseInYourEmployment(string expenseCategory)
        {
            ScenarioContext["TransactionNumber"] = _module.Expense.CreateExpense(out _expenseData, expenseCategory, isExpenseMenu: false, isYourEmployment: true);
            ScenarioContext["ExpenseTestData"] = _expenseData;
        }

        [Then(@"the expense should be created successfully")]
        public void ThenTheExpenseShouldBeCreatedSuccessfully()
        {
            _module.Common.ValidateSuccessBody(Messages.expenseIsSuccessfullyCreated);
            _module.Common.CloseWindow();
        }

        [When(@"the User completes the approval process")]
        public void WhenTheUserCompletesTheApprovalProcess()
        {
            _module.Expense.CompleteApprovalProcess(ScenarioContext["TransactionNumber"] as string);
        }

        [Then(@"the approval process should be completed successfully")]
        public void ThenTheApprovalProcessShouldBeCompletedSuccessfully()
        {
            _module.Common.ValidateSuccessBody(Messages.requestIsSuccessfullyApproved);
        }

        [Then(@"the status of the expense should be ""([^""]*)""")]
        public void ThenTheStatusOfTheExpenseShouldBe(string finished)
        {
            var transactionNo = ScenarioContext["TransactionNumber"] as string;
            _module.Expense.OpenWorkFlowAfterTheApproval();
            _module.Expense.ValidateWorkFlowState(transactionNo);
        }

        [When(@"the User check the expense types in Fixed registers")]
        public void WhenTheUserCheckTheExpenseTypesInFixedRegisters()
        {
            ScenarioContext["ExpenseCategoryDescription"] = _module.Expense.GetAllExpenseTypesInFixedRegistrars();
        }

        [Then(@"verify user should be able to see all added expense types\.")]
        public void ThenVerifyUserShouldBeAbleToSeeAllAddedExpenseTypes_()
        {
            _module.Expense.ValidateAllExpenseType(ScenarioContext["ExpenseCategoryDescription"] as List<string>);
        }

        [When(@"the user open the expense")]
        public void WhenTheUserOpenTheExpense()
        {
            _module.Common.ValueLookUp(ScenarioContext["TransactionNumber"] as string, Enum.Menu.Expense);
        }

        [Then(@"verify the added expense details")]
        public void ThenVerifyTheAddedExpenseDetails()
        {
            _module.Expense.ValidateExpenseDetails(ScenarioContext["ExpenseTestData"] as Dictionary<string, string>);
        }

        [Then(@"Expense category field should be disabled")]
        public void ThenExpenseCategoryFieldShouldBeDisabled()
        {
            _pageFactory.ExpensePage.ValidateExpenseCategoryIsDisabled();
        }

        [When(@"User creates a new expense '([^']*)' without adding scanned doc")]
        public void WhenUserCreatesANewExpenseWithoutAddingScannedDoc(string expenseCategory)
        {
            ScenarioContext["TransactionNumber"] = _module.Expense.CreateExpense(out _expenseData, expenseCategory, false, false);
            ScenarioContext["ExpenseTestData"] = _expenseData;
        }

        [Then(@"Expense should be created successfully")]
        public void ThenExpenseShouldBeCreatedSuccessfully()
        {
            _module.Common.ValidateSuccessBody(Messages.expenseIsSuccessfullyCreated);
            _module.Common.CloseWindow();
        }

        [When(@"I verify a workflow")]
        public void WhenIVerifyAWorkflow()
        {
            _module.Expense.OpenWorkFlow(ScenarioContext["TransactionNumber"].ToString());
        }

        [Then(@"A delay check should be progress in background\.")]
        public void ThenADelayCheckShouldBeProgressInBackground_()
        {
            var ownerName = _module.Expense.GetExpenseTaskOwner(ScenarioContext["TransactionNumber"].ToString());
            Assert.IsTrue(ownerName.ToLower() == ApplicationConfiguration.AppUserName.ToLower(), "Attach mising reciept taskowner " + ownerName + " is not same as logged in user  " + ApplicationConfiguration.AppUserName);
            _module.Common.ValidateProcessStep(WorkFlowSteps.AttachMissingReceipt);
            _pageFactory.WorkFlowCommonPage.ClickShowWorkFLowMap();
            var delayToReciept = _module.Common.GetTextOfAnyImageOnMap(MapImages.PausedTask);
            Assert.IsTrue(delayToReciept == WorkFlowSteps.DelayToCheckReceiptAttached.ToStringValue().RemoveSpaces().ToUpper(), delayToReciept + " text is not expected text " + WorkFlowSteps.DelayToCheckReceiptAttached.ToStringValue().RemoveSpaces().ToUpper());
            var userStep = _module.Common.GetTextOfAnyImageOnMap(MapImages.UserStep);
            Assert.IsTrue(userStep == WorkFlowSteps.AttachMissingReceipt.ToStringValue().RemoveSpaces().ToUpper(), userStep + " text is not expected text " + WorkFlowSteps.AttachMissingReceipt.ToStringValue().RemoveSpaces().ToUpper());
            _pageFactory.MapPage.ValidateTaskIsCompleted(WorkFlowSteps.DelayToCheckReceiptAttached);
            _pageFactory.MapPage.ValidateTaskIsPaused(WorkFlowSteps.AttachMissingReceipt);
        }

        [Then(@"The expense should go back to the initiator to add scanned doc\.")]
        public void ThenTheExpenseShouldGoBackToTheInitiatorToAddScannedDoc_()
        {
            Assert.IsTrue(_module.Common.WaitUntilTaskIsPresent(Tasks.AttachMissingReceiptTransNo, ScenarioContext["TransactionNumber"].ToString()), "New Task is not found");
            _module.Common.SelectTask(ScenarioContext["TransactionNumber"].ToString());
            //it is required to close the correct window
            System.Threading.Thread.Sleep(2000);
            _module.Common.CloseWindow();
        }

        [When(@"I search the expense on travel expenses enquiry")]
        public void WhenISearchTheExpenseOnTravelExpensesEnquiry()
        {
            _pageFactory.YourEmplomentPage.TravelExpensesEnquiry();
            _module.Expense.SearchExpense(ScenarioContext["TransactionNumber"].ToString());
        }

        [Then(@"I validate the expense details")]
        public void ThenIValidateTheExpenseDetails()
        {
            _pageFactory.YourEmplomentPage.ValidateExpenseDetails(ScenarioContext["ExpenseTestData"] as Dictionary<string, string>);
        }

        [When(@"the User uploads a document for a new expense '([^']*)'")]
        public void WhenTheUserUploadsADocumentForANewExpense(string expenseCategory)
        {
            _module.Expense.CreateExpense(out _expenseData, expenseCategory, fileSize: "MAXFILE");
        }

        [Then(@"the document uploaded should not exceed the the maximum size '([^']*)'")]
        public void ThenTheDocumentUploadedShouldNotExceedTheTheMaximumSize(string expenseCategory)
        {
            _module.Expense.ValidateFailedFileUpload();
        }

        [Then(@"the document should be uploaded successfully '(.*)'")]
        public void ThenTheDocumentShouldBeUploadedSuccessfully(string expenseCategory)
        {
            _module.Expense.CreateExpense(out _expenseData, expenseCategory, fileSize: "ALLOWEDFILE");
        }

        [When(@"the User add a new expense details")]
        public void WhenTheUserAddANewExpenseDetails()
        {
            ScenarioContext["ExpenseDetailsAdded"] = _module.Expense.AddExpenseDetails();
        }

        [Then(@"Expense details should be added successfully")]
        public void ThenExpenseDetailsShouldBeAddedSuccessfully()
        {
            Assert.IsTrue(Convert.ToBoolean(ScenarioContext["ExpenseDetailsAdded"]),
                 "Expense details are not successfully added");
        }

        [When(@"the user performs the following actions on the expense like :add,delete,copy")]
        public void WhenTheUserPerformsTheFollowingActionsOnTheExpenseLikeAddDeleteCopy()
        {
            ScenarioContext["isManipulationExpenseRowStatus"] = _module.Expense.ManipulateExpenseRows();
        }

        [Then(@"the adhoc actions should be executed successfully")]
        public void ThenTheAdhocActionsShouldBeExecutedSuccessfully()
        {
            Assert.IsTrue(Convert.ToBoolean(ScenarioContext["isManipulationExpenseRowStatus"]),
                 "Expense line manipulation action are not successfully executed");
        }

        [When(@"user upload the scanned document in Expense")]
        public void WhenUserUploadTheScannedDocumentInExpense()
        {
            _module.Expense.UploadDocumentInExpense();
        }

        [Then(@"File is uploaded successfully")]
        public void ThenFileIsUploadedSuccessfully()
        {
            _pageFactory.CommonPage.ValidateDocIsAttached();
        }

        [Then(@"User resubmit the expense claim")]
        public void ThenUserResubmitTheClaim()
        {
            _pageFactory.CommonPage.resubmit.Click();
        }
    }
}