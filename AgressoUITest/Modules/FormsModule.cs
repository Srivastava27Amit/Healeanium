using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.Pages;
using AgressoUITest.TestData;
using System;
using NUnit.Framework;
using System.Threading;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.Utils;
using System.Collections.Generic;
using Microsoft.SqlServer.Server;
using AgressoUITest.UserMessages;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AgressoUITest.Modules
{
    public class FormsModule
    {
        private readonly PageFactory _pageFactory;
        private readonly Module _module;
        
        public FormsModule(PageFactory pageFactory, Module module)
        {
            _pageFactory = pageFactory;
            _module = module;
        }

        public string FillBankDetailsWithField(BankDetailsData bankDetailsEntryData, BankDetails fieldName)
        {
            _pageFactory.BankDetailsPage.OpenBankDetailsExpense();
            _pageFactory.BankDetailsPage.EnterDescription(RandomUtils.RandomizeAlphabeticalString(8));
            switch (fieldName)
            {
                case BankDetails.BlankBankAccountNumber:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(bankDetailsEntryData.BankDetailsDataModel.BlankBankAccountNumber);
                    _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeNumericString(6));
                    break;
                case BankDetails.BlankSortCode:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeNumericString(8));
                    _pageFactory.BankDetailsPage.EnterSortCode(bankDetailsEntryData.BankDetailsDataModel.BlankSortCode);
                    break;
                case BankDetails.BlankBankAccountNumberAndSortCode:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(bankDetailsEntryData.BankDetailsDataModel.BlankBankAccountNumber);
                    _pageFactory.BankDetailsPage.EnterSortCode(bankDetailsEntryData.BankDetailsDataModel.BlankSortCode);
                    break;
                case BankDetails.FiveDigitSortCode:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeNumericString(8));
                    _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeNumericString(5));
                    break;
                case BankDetails.InvalidUKBankDetailsSupplied:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeAlphabeticalString(8));
                    _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeAlphabeticalString(6));
                    break;
                case BankDetails.InvalidInput:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeAlphanumericwithSpecialCharacterString(8));
                    _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeNumericString(6));
                    break;
                case BankDetails.ValidDetails:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeNumericString(8));
                    _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeNumericString(6));
                    break;
                case BankDetails.SevenDigitBankAccountNumber:
                    _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeNumericString(7));
                    _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeNumericString(6));
                    break;


                default:
                    break;
            }
            _pageFactory.CommonPage.Submit(false, isClickAgain: true);
            if (fieldName == BankDetails.BlankBankAccountNumber || fieldName == BankDetails.BlankBankAccountNumberAndSortCode || fieldName == BankDetails.BlankSortCode)
            {
                return null;
            }
            else
            {
                var taskNo = "NE" + _pageFactory.CommonPage.GetTaskNumber();
                return taskNo;
            }
            //catch (Exception ex) { return null; }
        }


        public void VerifyErrorMessageForBlankField(string fieldName)
        {
            switch (fieldName)
            {
                case "Bank Account Number":
                    _module.Common.ValidateErrorMessages(Messages.errorMessageBankAccountNumberIsBlank);
                    break;
                case "Sort Code":
                    _module.Common.ValidateErrorMessages(Messages.errorMessageSortCodeIsBlank);
                    break;
                case "Both Fields":
                    Assert.IsTrue(_pageFactory.BankDetailsPage.warningErrorIcon.IsDisplayed(), "Warning error icon is not displayed.");
                    break;
            }
            _pageFactory.CommonPage.Close();
        }

        public bool VerifyNewTask(string task, string formId, BankDetailsData bankDetailsEntryData)
        {
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.TaskPage.SelectTask(task);
            try
            {
                Console.WriteLine(  "warning");
                _pageFactory.TaskPage.SelectFormId(formId);
            }
            catch (Exception ex) { Console.WriteLine("warninggg"); }
            _pageFactory.BankDetailsPage.EnterBankAccountNumber(RandomUtils.RandomizeNumericString(8));
            _pageFactory.BankDetailsPage.EnterSortCode(RandomUtils.RandomizeNumericString(6));
            _pageFactory.BankDetailsPage.ResubmitDetails();
            _pageFactory.CommonPage.Close();
            return true;
        }
      
        public BankDetailsData CreateNewBankDetailsOfExpense(BankDetailsData bankDetailsData)
        {
            _pageFactory.BankDetailsPage.OpenBankDetailsExpense();
            bankDetailsData = _pageFactory.BankDetailsPage.FillBankDetails(bankDetailsData);
            _pageFactory.CommonPage.Submit(false, isClickAgain: true);
            var taskNo = "NE" + _pageFactory.CommonPage.GetTaskNumber();
            //Thread.Sleep(10000);
            bankDetailsData.FormId = taskNo;
            return bankDetailsData;
        }

        public bool ValidateNewBankDetailsWorkFlowState(string formID)
        {
            _pageFactory.WorkFlowCommonPage.SearchBankExpenseFormId(formID);
            _pageFactory.WorkFlowCommonPage.SelectHistoricalAlso();
            var isResult = _pageFactory.WorkFlowCommonPage.ValidateWorkFlowState(_pageFactory.WorkFlowCommonPage._attributeFilter, WorkFlowStatus.Finished.ToString(), formID, timeout: Constants.TenMinWait);
            _pageFactory.WorkFlowCommonPage.ValidateTheResourceId();
            return isResult;
        }

        public bool CompleteWorkFlow(string formID, bool isRejectedFlow = false)
        {
            _pageFactory.WorkFlowCommonPage.SearchBankExpenseFormId(formID);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultIsExist(_pageFactory.WorkFlowCommonPage._attributeFilter, formID, Menu.Forms);

            if (isRejectedFlow)
            {
                _pageFactory.WorkFlowCommonPage.ValidateTaskOwnerIsNotExist(_pageFactory.WorkFlowCommonPage._attributeFilter, formID, ApplicationConfiguration.AppUserName.ToUpper());
            }
            CompleteFirstLevelApprovalProcess(formID, WorkFlowSteps.APMgrExpSupplierBankDetailsApproval, approverIndex: 1, approverName: _pageFactory.BankDetailsPage.newBankDetailsApprovalName);
            _pageFactory.WorkFlowCommonPage.SearchBankExpenseFormId(formID);
            _pageFactory.WorkFlowCommonPage.SelectHistoricalAlso();
            return _pageFactory.WorkFlowCommonPage.ValidateWorkFlowState(_pageFactory.WorkFlowCommonPage._attributeFilter, WorkFlowStatus.Finished.ToString(), formID, timeout: Constants.TenMinWait);
        }

        public bool RejectWorkFlow(string formID, out int noOfTask)
        {
            try { noOfTask = Convert.ToInt32(_pageFactory.TaskPage.GetTaskCount(WorkFlowSteps.BankDetailsAmendmentRejected.ToStringValue())); } catch { noOfTask = 0; }
            Console.WriteLine("bank details reject notification before reject the bank expense {0}", noOfTask);
            _pageFactory.WorkFlowCommonPage.SearchBankExpenseFormId(formID);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultIsExist(_pageFactory.WorkFlowCommonPage._attributeFilter, formID, Menu.Forms);
            CompleteFirstLevelApprovalProcess(formID, WorkFlowSteps.APMgrExpSupplierBankDetailsApproval, true, approverIndex: 1, approverName: _pageFactory.BankDetailsPage.newBankDetailsApprovalName);
            _pageFactory.WorkFlowCommonPage.SearchBankExpenseFormId(formID);
            return _pageFactory.WorkFlowCommonPage.ValidateTextInWorkFlow(WorkFlowStatus.Rejected.ToString(), isClickLoad: true, timeout: Constants.SevenMinWait);
        }

        public bool ReSubmitTheDetails(string formId)
        {
            _pageFactory.TaskPage.SelectTask(WorkFlowSteps.BankDetailsAmendmentRejected.ToStringValue());
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.TaskPage.SelectFormId(formId);
            _pageFactory.BankDetailsPage.ResubmitDetails();

            return true;
        }

        public string AddNewUser()
        {
            _pageFactory.NewUserPage.FillNewUserDetails();
            return _pageFactory.CommonPage.GetTaskNumber();
        }

        public bool CompleteWorkflowOfNewUser(string formId)
        {
            _pageFactory.WorkFlowCommonPage.OpenItemToFollowUp();
            _pageFactory.WorkFlowCommonPage.newUserFlowIcon.ClickElement();
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.WorkFlowCommonPage.SelectActive();
            var taskOwnerName = CompleteFirstLevelApprovalProcess(formId, WorkFlowSteps.NewUserApproval, approverIndex: 2, approverName: _pageFactory.NewUserPage.lineManagerUserID);
            return true;
        }

        public string GetTheTaskOwner(string formId)
        {
            string ownerName;
            _pageFactory.WorkFlowCommonPage.SearchBankExpenseFormId(formId);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultIsExist(_pageFactory.WorkFlowCommonPage._attributeFilter, formId, Menu.Forms);
            var taskOwnerName = _pageFactory.WorkFlowCommonPage.GetTheTaskOwnerDetails(_pageFactory.WorkFlowCommonPage._attributeFilter, formId, timeOut: Constants.NineMinWait);
            var processStep = _pageFactory.WorkFlowCommonPage.GetProcessStep();
            Assert.IsTrue(processStep.Contains(WorkFlowSteps.APMgrExpSupplierBankDetailsApproval.ToStringValue()), processStep + " Process step is not as expected " + WorkFlowSteps.APMgrExpSupplierBankDetailsApproval.ToStringValue());
            _pageFactory.WorkFlowCommonPage.ClickShowWorkFLowMap();
            _pageFactory.MapPage.ValidateApprovalState(out ownerName);
            _pageFactory.WorkFlowCommonPage.CloseShowWorkFLowMap();
            return _pageFactory.BankDetailsPage.newBankDetailsApprovalName;
        }

        public void ValidateBankAccountAndSortCodeAreDisabled()
        {
            _pageFactory.BankDetailsPage.bankAccountNumber.ScrollToElement();
            Assert.IsTrue(_pageFactory.BankDetailsPage.bankAccountNumber.GetAttribute(ElementAttribute.ReadOnly.ToStringValue()) == "true", "BankAccount field for approver is not disabled");
            Assert.IsTrue(_pageFactory.BankDetailsPage.sortCodeNumber.GetAttribute(ElementAttribute.ReadOnly.ToStringValue()) == "true", "Sort Code field for approver is not disabled");
        }

        public BankDetailsData UpdateBankDetails(BankDetailsData bankDetailsData)
        {
            _pageFactory.BankDetailsPage.OpenBankDetailsExpense();
            _pageFactory.BankDetailsPage.EnterFormId(bankDetailsData.FormId);
            bankDetailsData = _pageFactory.BankDetailsPage.FillBankDetails(bankDetailsData);
            _pageFactory.CommonPage.Submit(false, isClickAgain: true);
            var taskNo = "NE" + _pageFactory.CommonPage.GetTaskNumber();
            bankDetailsData.FormId = taskNo;
            return bankDetailsData;
        }

        public void ValidateBankDetailsAreUpdated(string bankAccountNumber, string sortCode)
        {
            string accountNumber = _pageFactory.BankDetailsPage.bankAccountNumber.Text.RemoveSpaces() == string.Empty ? _pageFactory.BankDetailsPage.bankAccountNumber.GetAtrributeValue() : _pageFactory.BankDetailsPage.bankAccountNumber.Text;
            string sortcodeText = _pageFactory.BankDetailsPage.sortCodeNumber.Text.RemoveSpaces() == string.Empty ? _pageFactory.BankDetailsPage.sortCodeNumber.GetAtrributeValue() : _pageFactory.BankDetailsPage.sortCodeNumber.Text;
            Assert.IsTrue(accountNumber == bankAccountNumber, bankAccountNumber + "bank account number is not updated " + accountNumber);
            Assert.IsTrue(sortcodeText == sortCode, sortCode + "Sort code is not updated " + sortcodeText);
        }

        public void ValidateAllFormDetailsArePopulated(BankDetailsData bankDetailsData)
        {
            string accountNumber = _pageFactory.BankDetailsPage.bankAccountNumber.Text.RemoveSpaces() == string.Empty ? _pageFactory.BankDetailsPage.bankAccountNumber.GetAtrributeValue() : _pageFactory.BankDetailsPage.bankAccountNumber.Text;
            string sortcodeText = _pageFactory.BankDetailsPage.sortCodeNumber.Text.RemoveSpaces() == string.Empty ? _pageFactory.BankDetailsPage.sortCodeNumber.GetAtrributeValue() : _pageFactory.BankDetailsPage.sortCodeNumber.Text;
            Assert.IsTrue(accountNumber == bankDetailsData.BankAccountNumber, "bank account number is not populated and value is " + accountNumber);
            Assert.IsTrue(sortcodeText == bankDetailsData.SortCode, "Sort code is not populated and value is " + sortcodeText);
            //commented until discussion is done with manual team
            //Assert.IsTrue(!string.IsNullOrEmpty(_pageFactory.BankDetailsPage.resourceId.GetAtrributeValue()), "resource id is not populated and value is " + _pageFactory.BankDetailsPage.resourceId.GetAtrributeValue());
            Assert.IsTrue(!string.IsNullOrEmpty(_pageFactory.BankDetailsPage.userName.GetAtrributeValue()), "username is not populated and value is " + _pageFactory.BankDetailsPage.userName.GetAtrributeValue());
            Assert.IsTrue(!string.IsNullOrEmpty(_pageFactory.BankDetailsPage.supplierId.GetAtrributeValue()), "supplier is not populated and value is " + _pageFactory.BankDetailsPage.supplierId.GetAtrributeValue());
            Assert.IsTrue(_pageFactory.BankDetailsPage.formDescription.GetAtrributeValue() == bankDetailsData.Description, " form description is not populated and value is " + _pageFactory.BankDetailsPage.formDescription.GetAtrributeValue());
        }

        private string CompleteFirstLevelApprovalProcess(string formId, WorkFlowSteps worfFlowSteps, bool isReject = false, int approverIndex = 0, string approverName = "")
        {
            string ownerName;
            var taskOwnerName = _pageFactory.WorkFlowCommonPage.GetTheTaskOwnerDetails(_pageFactory.WorkFlowCommonPage._attributeFilter, formId, approverIndex, timeOut: Constants.NineMinWait);
            var processStep = _pageFactory.WorkFlowCommonPage.GetProcessStep();
            Assert.IsTrue(processStep.Contains(worfFlowSteps.ToStringValue()), processStep + " Process step is not as expected " + WorkFlowSteps.APMgrExpSupplierBankDetailsApproval.ToStringValue());
            _pageFactory.WorkFlowCommonPage.ClickShowWorkFLowMap();
            _pageFactory.MapPage.ValidateApprovalState(out ownerName);
            _pageFactory.WorkFlowCommonPage.CloseShowWorkFLowMap();

            if (approverName != string.Empty)
                taskOwnerName = approverName;
            if (isReject)
            {
                _pageFactory.TaskPage.RejectTask(taskOwnerName, worfFlowSteps.ToStringValue(), isFormApproval: true, formId: formId, isCheckCloseActivity: true);
            }
            else
            {
                _pageFactory.TaskPage.ApproveTask(taskOwnerName, worfFlowSteps.ToStringValue(), isFormApproval: true, formId: formId, isCheckCloseActivity: true);
            }
            return taskOwnerName;
        }
    }
}
