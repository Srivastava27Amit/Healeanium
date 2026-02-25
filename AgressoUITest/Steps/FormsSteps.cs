using AgressoUITest.Enum;
using AgressoUITest.Modules;
using AgressoUITest.Pages;
using AgressoUITest.TestData;
using AgressoUITest.UserMessages;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using WebUIFramework.Utils;

namespace AgressoUITest.Steps
{
    [Binding]
    public class FormsSteps : BaseStep
    {
        private readonly Module _module;
        private BankDetailsData _bankDetailsData;

        public FormsSteps(ScenarioContext scenarioContext, Module module, BankDetailsData bankDetailsData) : base(scenarioContext)
        {
            _module = module;
            _bankDetailsData = bankDetailsData;
        }

        [When(@"I insert new bank Details with valid account details for supplier expense")]
        public void WhenIInsertNewBankDetailsWithValidAccountDetailsForSupplierExpense()
        {
            _bankDetailsData = _module.Forms.CreateNewBankDetailsOfExpense(_bankDetailsData);
            ScenarioContext["FormID"] = _bankDetailsData.FormId;
        }

        [Then(@"supplier bank details are successfully inserted")]
        public void ThenSupplierBankDetailsAreSuccessfullyInserted()
        {
            _module.Common.ValidateSuccessBody(Messages.bankExpenseUkDetailsIsSuccessFullySubmitted.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Common.CloseWindow();
        }

        [Then(@"supplier expense's Bank Details workflow should be finished")]
        public void ThenSupplierExpensesBankDetailsWorkflowShouldBeFinished()
        {
            Assert.IsTrue((bool)ScenarioContext["isWorkFlowFinished"] == true, "Workflow status is not finished");
            _module.Common.CloseWindow();
        }

        [When(@"I verify the state of new bank Details workflow")]
        public void WhenIVerifyTheStateOfNewBankDetailsWorkflow()
        {
            ScenarioContext["isWorkFlowFinished"] = _module.Forms.ValidateNewBankDetailsWorkFlowState(ScenarioContext["FormID"].ToString());
        }

        [Then(@"workflow's state should be finished")]
        public void ThenWorkflowsStateShouldBeFinished()
        {
            ThenSupplierExpensesBankDetailsWorkflowShouldBeFinished();
        }

        [When(@"Approver approves the task")]
        public void WhenApproverApprovesTheTask()
        {
            ScenarioContext["IsTaskApproved"] = _module.Common.ApproveTask();
        }

        [When(@"Approver open the task")]
        public void WhenApproverOpenTheTask()
        {
            string taskOwner = _module.Forms.GetTheTaskOwner(ScenarioContext["FormID"].ToString());
            _module.Common.OpenTask(taskOwner, WorkFlowSteps.APMgrExpSupplierBankDetailsApproval.ToStringValue(), isFormApproval: true, formId: ScenarioContext["FormID"].ToString());
        }

        [Then(@"Task should be approved")]
        public void ThenTaskShouldBeApproved()
        {
            Assert.IsTrue(Convert.ToBoolean(ScenarioContext["IsTaskApproved"]), "Task is not approved");
        }

        [Then(@"Bank account number and sort code should be disabled for approver")]
        public void ThenBankAccountNumberAndSortCodeShouldBeDisabledForApprover()
        {
            _module.Forms.ValidateBankAccountAndSortCodeAreDisabled();
        }

        [When(@"I complete the workflow of new bank details")]
        public void WhenICompleteTheWorkflowOfNewBankDetails()
        {
            ScenarioContext["isWorkFlowFinished"] = _module.Forms.CompleteWorkFlow(ScenarioContext["FormID"].ToString());
        }

        [When(@"Approver reject the new bank details of supplier expense")]
        public void WhenApproverRejectTheNewBankDetailsOfSupplierExpense()
        {
            ScenarioContext["isWorkFlowRejected"] = _module.Forms.RejectWorkFlow(ScenarioContext["FormID"].ToString(), out int noOfTask);
            ScenarioContext["NoOfTask"] = noOfTask;
        }

        [Then(@"New Bank Details of supplier expense is rejected")]
        public void ThenNewBankDetailsOfSupplierExpenseIsRejected()
        {
            Assert.IsTrue((bool)ScenarioContext["isWorkFlowRejected"] == true, "Workflow is not rejected");
            _module.Common.CloseWindow();
        }

        [When(@"I complete the rejected workflow of supplier Bank Details")]
        public void WhenICompleteTheRejectedWorkflowOfSupplierBankDetails()
        {
            ScenarioContext["isWorkFlowFinished"] = _module.Forms.CompleteWorkFlow(ScenarioContext["FormID"].ToString(), isRejectedFlow: true);
        }

        [Then(@"new expense supplier workflow should be finished")]
        public void ThenNewExpenseSupplierWorkflowShouldBeFinished()
        {
            Assert.IsTrue((bool)ScenarioContext["isWorkFlowFinished"] == true, "Workflow status is not finished");
            _module.Common.CloseWindow();
        }

        [Then(@"I get notification that Bank details amendment rejected")]
        public void ThenIGetNotificationThatBankDetailsAmendmentRejected()
        {
            Assert.IsTrue(_module.Common.WaitUntilTaskCountIsIncreased(WorkFlowSteps.BankDetailsAmendmentRejected, Convert.ToInt16(ScenarioContext["NoOfTask"])) == true, "Bank details amendment rejected notification is not found");
        }

        [When(@"I resubmit the bank details")]
        public void WhenIResubmitTheBankDetails()
        {
            ScenarioContext["isWorkFlowResubmitted"] = _module.Forms.ReSubmitTheDetails(ScenarioContext["FormID"].ToString());
        }

        [Then(@"Bank details are resubmitted successfully\.")]
        public void ThenBankDetailsAreResubmittedSuccessfully_()
        {
            Assert.IsTrue((bool)ScenarioContext["isWorkFlowResubmitted"] == true, "Workflow is not resubmitted");
            _module.Common.ValidateSuccessBody(Messages.requestIsSuccessfullyApproved);

            _module.Common.CloseWindow();
        }

        [When(@"I add new user")]
        public void WhenIAddNewUser()
        {
            ScenarioContext["FormID"] = _module.Forms.AddNewUser();
        }

        [Then(@"User should add successfully")]
        public void ThenUserShouldAddSuccessfully()
        {
            _module.Common.ValidateSuccessBody(Messages.changesSavedSuccessfully.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Common.CloseWindow();
        }

        [When(@"I complete the workflow of new user")]
        public void WhenICompleteTheWorkflowOfNewUser()
        {
            ScenarioContext["isNewUserWorkFlowApproved"] = _module.Forms.CompleteWorkflowOfNewUser(ScenarioContext["FormID"].ToString());
        }

        [Then(@"New user workflow should be completed")]
        public void ThenNewUserWorkflowShouldBeCompleted()
        {
            Assert.IsTrue((bool)ScenarioContext["isNewUserWorkFlowApproved"] == true, "New user workflow is not approved");
        }
        
        [When(@"user submits Bank details form with valid details")]
        public void WhenUserSubmitsBankDetailsFormWithValidDetails()
        {
            ScenarioContext["FormID"] =  _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.ValidDetails);
            _module.Common.ValidateSuccessBody(Messages.bankExpenseUkDetailsIsSuccessFullySubmitted.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Common.CloseWindow();
        }

        [When(@"user submits a Bank details form with Bank Account Number field blank when Sort Code is entered")]
        public void WhenUserSubmitsABankDetailsFormWithBankAccountNumberFieldBlankWhenSortCodeIsEntered()
        {
            _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.BlankBankAccountNumber);
        }

        [When(@"user submits a Bank details form with Sort Code field blank when Bank Account Number is entered")]
        public void WhenUserSubmitsABankDetailsFormWithSortCodeFieldBlankWhenBankAccountNumberIsEntered()
        {
            _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.BlankSortCode);
        }

        [When(@"user submits Bank details form with Bank Account Number and Sort Code field blank")]
        public void WhenUserSubmitsBankDetailsFormWithBankAccountNumberAndSortCodeFieldBlank()
        {
            _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.BlankBankAccountNumberAndSortCode);
        }

        [When(@"user submits a Bank details form with a five digit Sort Code")]
        public void WhenUserSubmitsABankDetailsFormWithAFiveDigitSortCode()
        {
            ScenarioContext["FormID"] = _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.FiveDigitSortCode);
        }

        [When(@"user submits Bank details form with invalid Bank Account Number and Sort Code")]
        public void WhenUserSubmitsBankDetailsFormWithInvalidBankAccountNumberAndSortCode()
        {
            ScenarioContext["FormID"] = _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.InvalidUKBankDetailsSupplied);
        }

        [When(@"user submits Bank details form with string input and special chars in Bank Account Number and Sort Code fields")]
        public void WhenUserSubmitsBankDetailsFormWithStringInputAndSpecialCharsInBankAccountNumberAndSortCodeFields()
        {
            ScenarioContext["FormID"] = _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.InvalidInput);
        }

        [Then(@"error message should be displayed for (.*)")]
        public void ThenErrorMessageShouldBeDisplayedForField(string fieldName)
        {
            _module.Forms.VerifyErrorMessageForBlankField(fieldName);
        }

        [Then(@"user verifies validation of Sort Code")]
        public void ThenUserVerifiesValidationOfSortCode()
        {
            _module.Common.ValidateSuccessBody(Messages.bankExpenseUkDetailsIsSuccessFullySubmitted.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Common.CloseWindow();
            Assert.IsTrue(_module.Forms.VerifyNewTask(Messages.invalidTaskTitle.ToString(), ScenarioContext["FormID"].ToString(), _bankDetailsData) == true, "User has not submitted an invalid task");
        }

        [Then(@"user verifies validation of Bank Account Number and Sort Code")]
        [Then(@"verify user able to submit string input and special chars in Bank Account Number and Sort Code fields")]
        public void ThenVerifyUserAbleToSubmitStringInputAndSpecialCharsInBankAccountNumberAndSortCodeFields()
        {
            _module.Common.ValidateSuccessBody(Messages.bankExpenseUkDetailsIsSuccessFullySubmitted.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Common.CloseWindow();
            Assert.IsTrue(_module.Forms.VerifyNewTask(Messages.invalidTaskTitle.ToString(), ScenarioContext["FormID"].ToString(), _bankDetailsData) == true, "User has not submitted an invalid task");
        }

        [Then(@"user verifies validation of bank account number in Bank Details Submission Form")]
        public void ThenUserVerifiesValidationOfBankAccountNumberInBankDetailsSubmissionForm()
        {
            ScenarioContext["FormID"] = _module.Forms.FillBankDetailsWithField(_bankDetailsData, BankDetails.SevenDigitBankAccountNumber);
            _module.Common.ValidateSuccessBody(Messages.bankExpenseUkDetailsIsSuccessFullySubmitted.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Common.CloseWindow();
            Assert.IsTrue(_module.Forms.VerifyNewTask(Messages.invalidTaskTitle.ToString(), ScenarioContext["FormID"].ToString(), _bankDetailsData) == true, "User has not submitted a form with a bank account number less than 8 digits");
        }

        [When(@"I update the account number and sort of new bank details")]
        public void WhenIUpdateTheAccountNumberAndSortOfNewBankDetails()
        {
            _module.Common.CloseWindow();
            _bankDetailsData = _module.Forms.UpdateBankDetails(_bankDetailsData);
        }

        [Then(@"Bank details should be updated")]
        public void ThenBankDetailsShouldBeUpdated()
        {
            _module.Common.ValidateSuccessBody(Messages.changesNotEffectUntilApproved.Replace("**ReplaceText**", ScenarioContext["FormID"].ToString()));
            _module.Forms.ValidateBankDetailsAreUpdated(_bankDetailsData.BankAccountNumber, _bankDetailsData.SortCode);
        }

        [When(@"I open the bank details form by value lookup option")]
        public void WhenIOpenTheBankDetailsFormByValueLookupOption()
        {
            try { _module.Common.ValueLookUp(_bankDetailsData.FormId, Menu.Forms, isOpenMenu: false); } catch { }
        }

        [Then(@"All the form details should be displayed")]
        public void ThenAllTheFormDetailsShouldBeDisplayed()
        {
            _module.Forms.ValidateAllFormDetailsArePopulated(_bankDetailsData);
        }
    }
}
