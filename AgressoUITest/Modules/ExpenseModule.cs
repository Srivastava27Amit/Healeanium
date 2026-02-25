using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.Pages;
using NUnit.Framework;

using System;
using System.Collections.Generic;
using System.Linq;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.Utils;
using AgressoUITest.TestData;
using ExpenseData = AgressoUITest.Enum.ExpenseData;

namespace AgressoUITest.Modules
{
    public class ExpenseModule
    {
        private readonly PageFactory _pageFactory;
        private readonly string _maxSizeFileDocName = "MAXFILETESTDOC";

        public ExpenseModule(PageFactory pageFactory)
        { _pageFactory = pageFactory; }

        public string CreateExpense(out Dictionary<string, string> expenseData, string expenseCategory = "Any", bool isAttachedDoc = true, bool isExpenseMenu = true, string fileSize = "Any", bool isYourEmployment = false)
        {
            expenseData = new Dictionary<string, string>();
            if (isExpenseMenu)
                _pageFactory.ExpensePage.OpenExpenseForm();
            else
                _pageFactory.YourEmplomentPage.OpenExpenseYourEmployment();
            var claim = DateUtility.GetLastMonthAndCurrentYear();
            _pageFactory.ExpensePage.EnterClaim(claim);
            expenseData.Add(Enum.ExpenseData.Claim.ToString(), claim);
            _pageFactory.ExpensePage.AddExpense();
            var amount = RandomUtils.RandomizeNumericString(2);
            if (expenseCategory != "Any")
            {
                _pageFactory.ExpensePage.SelectCategory(expenseCategory);
                expenseData.Add(ExpenseData.ExpenseCategory.ToString(), expenseCategory);
            }
            else
            {
                var category = _pageFactory.ExpensePage.SelectAnyCategory(isAttachedDoc, isYourEmployment);
                expenseData.Add(ExpenseData.ExpenseCategory.ToString(), category);
            }
            _pageFactory.ExpensePage.EnterExpenseDescription("CreateExpense");
            expenseData.Add(ExpenseData.ExpenseCategoryDescription.ToString(), "CreateExpense");
            _pageFactory.ExpensePage.EnterAmount(amount);
            expenseData.Add(ExpenseData.AmountCurr.ToString(), amount + ".00");

            if (fileSize == UploadedFile.MaxFile.ToStringValue())
            {
                try
                {
                    _pageFactory.CommonPage.AddDocument(_maxSizeFileDocName);
                }
                catch (Exception)
                { }
                return "";
            }
            else if (fileSize == UploadedFile.AllowedFile.ToStringValue())
            {
                _pageFactory.CommonPage.AddDocument();
                _pageFactory.CommonPage.CloseAddDocumentWindow();
                return "";
            }
            else
            {
                _pageFactory.CommonPage.SaveAsDraft(true);

                var transactionNumber = _pageFactory.CommonPage.GetTaskNumber();
                expenseData.Add(ExpenseData.TransactionNumber.ToString(), transactionNumber);
                expenseData.Add(ExpenseData.WorflowStatus.ToString(), WorkFlowStatus.Finished.ToString());
                _pageFactory.CommonPage.OK();
                expenseData.Add(ExpenseData.Amount.ToString(), _pageFactory.ExpensePage.GetAmount());
                if (isAttachedDoc)
                {
                    _pageFactory.CommonPage.AddDocument();
                    _pageFactory.CommonPage.CloseAddDocumentWindow();
                }
                _pageFactory.CommonPage.Submit();
                return transactionNumber;
            }
        }

        public void SubmitExpense()
        {
            _pageFactory.CommonPage.Submit();
        }

        public void UploadDocumentInExpense()
        {
            _pageFactory.CommonPage.SaveAsDraft(true);
            _pageFactory.CommonPage.OK();
            _pageFactory.CommonPage.AddDocument();
            _pageFactory.CommonPage.CloseAddDocumentWindow(true);
            _pageFactory.CommonPage.Submit(true);
            _pageFactory.CommonPage.GetTaskNumber();
            _pageFactory.CommonPage.OK();
        }

        public bool AddExpenseDetails()
        {
            _pageFactory.ExpensePage.OpenExpenseForm();
            var claim = DateUtility.GetLastMonthAndCurrentYear();
            _pageFactory.ExpensePage.EnterClaim(claim);
            _pageFactory.ExpensePage.AddExpense();
            var amount = RandomUtils.RandomizeNumericString(2);
            _pageFactory.ExpensePage.SelectAnyCategory(false);
            _pageFactory.ExpensePage.EnterExpenseDescription("CreateExpense");
            _pageFactory.ExpensePage.EnterAmount(amount);
            return true;
        }

        public bool ManipulateExpenseRows()
        {
            _pageFactory.ExpensePage.CopyExpenseRow();
            _pageFactory.ExpensePage.ValidateExpenseRowIsCopied();
            _pageFactory.ExpensePage.DeleteExpenseRow();
            _pageFactory.ExpensePage.ValidateExpenseRowIsDeleted();
            return true;
        }

        public void ValidateWorkFlowState(string transactionNo)
        {
            _pageFactory.WorkFlowCommonPage.ClickWorkFlowEnquiryExpense();
            _pageFactory.WorkFlowCommonPage.ValidateWorkFlowState(_pageFactory.WorkFlowCommonPage._transactionNo, WorkFlowStatus.Finished.ToString(), transactionNo, timeout: Constants.VeryLongWait);
            _pageFactory.WorkFlowCommonPage.ClickShowWorkFLowMap();
            _pageFactory.MapPage.ValidateAllTaskAreCompletedOnMap();
            _pageFactory.WorkFlowCommonPage.CloseShowWorkFLowMap();
            _pageFactory.Browser.SwitchToFrame();
        }

        public void CompleteApprovalProcess(string transactionNumber)
        {
            _pageFactory.ExpensePage.OpenExpenseMenu();
            _pageFactory.WorkFlowCommonPage.SearchExpense(transactionNumber);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultIsExist(_pageFactory.WorkFlowCommonPage._transactionNo, transactionNumber);
            var approvalName = _pageFactory.WorkFlowCommonPage.GetTheTaskOwnerDetails(_pageFactory.WorkFlowCommonPage._transactionNo, transactionNumber, timeOut: Constants.SevenMinWait);
            _pageFactory.WorkFlowCommonPage.ClickShowWorkFLowMap();
            _pageFactory.MapPage.ValidateApprovalState(out approvalName);
            _pageFactory.WorkFlowCommonPage.CloseShowWorkFLowMap();
            _pageFactory.TaskPage.ApproveTask(approvalName, transactionNumber, isCheckCloseActivity: true);
        }

        public void OpenWorkFlow(string transactionNumber)
        {
            _pageFactory.ExpensePage.OpenExpenseMenu();
            _pageFactory.WorkFlowCommonPage.SearchExpense(transactionNumber);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultIsExist(_pageFactory.WorkFlowCommonPage._transactionNo, transactionNumber);
        }

        public void OpenWorkFlowAfterTheApproval()
        {
            _pageFactory.CommonPage.LogOut();
            _pageFactory.CommonPage.Login(ApplicationConfiguration.AppUserName);
            _pageFactory.ExpensePage.OpenExpenseMenu();
        }

        public List<string> GetAllExpenseTypesInFixedRegistrars()
        {
            _pageFactory.ExpensePage.OpenExpenseMenu();
            _pageFactory.ExpensePage.fixedRegistrars.ClickElement();
            _pageFactory.ExpensePage.expenseTypes.ClickElement();

            List<string> listCategory = new List<string>();
            for (int index = 0; index < _pageFactory.ExpensePage.AllExpenseCategoryDescription().Count; index++)
            {
                listCategory.Add(_pageFactory.ExpensePage.allExpenseCategoryDescription[index].Text);
            }
            Console.WriteLine("Fixed registrar expense category count {0}", listCategory.Count);
            _pageFactory.CommonPage.Close();
            return listCategory;
        }

        public void ValidateAllExpenseType(List<string> listExpensecategory)
        {
            _pageFactory.ExpensePage.OpenExpenseForm();
            _pageFactory.ExpensePage.EnterClaim(DateUtility.GetLastMonthAndCurrentYear());
            _pageFactory.ExpensePage.AddExpense();
            _pageFactory.ExpensePage.openExpenseCategory.ClickElement();
            var expenseCatogoriesDescription = _pageFactory.ExpensePage.GetAllExpenseCategory();
            expenseCatogoriesDescription.Sort();
            listExpensecategory.Sort();
            Console.WriteLine("expense category count on expense page {0}", expenseCatogoriesDescription.Count);
            Assert.IsTrue(expenseCatogoriesDescription.SequenceEqual(listExpensecategory), "Expense types in Expense type page and Create expense page are not equal");
        }

        public void ValidateExpenseDetails(Dictionary<string, string> expenseData)
        {
            _pageFactory.ExpensePage.ValidateExpenseDetails(expenseData);
        }

        public string GetExpenseTaskOwner(string transactionNumber)
        {
            return _pageFactory.WorkFlowCommonPage.GetTheTaskOwnerDetails(_pageFactory.WorkFlowCommonPage._transactionNo, transactionNumber, timeOut: Constants.SevenMinWait);
        }

        public void SearchExpense(string transactionNumber)
        {
            _pageFactory.WorkFlowCommonPage.SearchExpenseOnTravelEnquiry(transactionNumber);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultExist();
        }

        public void ValidateExpenseDetailsAtTravelExpenseEnquiry(Dictionary<string, string> expenseData)
        {
            _pageFactory.YourEmplomentPage.ValidateExpenseDetails(expenseData);
        }

        public void ValidateFailedFileUpload()
        {
            _pageFactory.ExpensePage.ValidateFailedFileUpload();
            _pageFactory.CommonPage.Close();
        }
    }
}