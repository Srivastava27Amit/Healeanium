using AgressoUITest.Enum;
using AgressoUITest.Pages;
using AgressoUITest.SQLQuery;
using AgressoUITest.TestData;
using AgressoUITest.UserMessages;
using NUnit.Framework;
using System;
using System.IO;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Modules
{
    public class RequisitionModule
    {
        private readonly PageFactory _pageFactory;
        private readonly SqlFuntions _sqlFuntions;
        private readonly Module _module;

        public RequisitionModule(PageFactory pageFactory, Module module)
        {
            _pageFactory = pageFactory;
            _module = module;
            _sqlFuntions = new SqlFuntions();
        }

        public string CreateRequisitionEntry(RequisitionEntryData requisitionEntryData)
        {
            _pageFactory.RequisitionsEntryPage.OpenRequisitionEntry();
            _pageFactory.RequisitionsEntryPage.SelectSupplier(requisitionEntryData.Supplier);
            _pageFactory.RequisitionsEntryPage.SelectEmailPO();
            _pageFactory.CommonPage.Add();
            _pageFactory.RequisitionsEntryPage.EnterProductCode(requisitionEntryData.ProductCode);
            _pageFactory.RequisitionsEntryPage.EnterPrice(requisitionEntryData.Price);
            return AddGAAnalysisAndSaveRequisition(requisitionEntryData);
        }

        public bool AddRequisitionEntryDetails(RequisitionEntryData requisitionEntryData)
        {
            _pageFactory.Browser.SwitchToDefault();
            _pageFactory.RequisitionsEntryPage.OpenRequisitionEntry();
            _pageFactory.RequisitionsEntryPage.SelectSupplier(requisitionEntryData.Supplier);
            _pageFactory.RequisitionsEntryPage.SelectEmailPO();
            _pageFactory.RequisitionsEntryPage.EnterReference(requisitionEntryData.YourReference);
            _pageFactory.RequisitionsEntryPage.EnterMessageToSupplier(requisitionEntryData.MessageToSupplier);
            _pageFactory.CommonPage.Add();
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.RequisitionsEntryPage.EnterProductCode(requisitionEntryData.ProductCode);
            _pageFactory.RequisitionsEntryPage.EnterDeliveryDate(DateTime.Now.AddDays(1).ToDateFormat(DateUtility.DateFormat.DDMMYYYY));
            _pageFactory.RequisitionsEntryPage.EnterPrice(requisitionEntryData.Price);
            return true;
        }

        public string AddGAAnalysisAndSaveRequisition(RequisitionEntryData requisitionEntryData)
        {
            var taskNumber = string.Empty;
            _pageFactory.RequisitionsEntryPage.EnterProject(requisitionEntryData.Project, requisitionEntryData.IsManipulateRequisitionLine, requisitionEntryData.Client);
            if (requisitionEntryData.IsDocumentAttached)
            {
                _pageFactory.CommonPage.AddDocument();
                _pageFactory.CommonPage.CloseAddDocumentWindow();
            }
            _pageFactory.CommonPage.Save(true);
            _pageFactory.CommonPage.Yes();
            try { taskNumber = _pageFactory.CommonPage.GetTaskNumber(); }
            catch
            {
                _pageFactory.CommonPage.Save(true);
                _pageFactory.CommonPage.Yes();
                taskNumber = _pageFactory.CommonPage.GetTaskNumber();
            }
            return taskNumber;
        }

        public bool ManipulateRequisitionLine()
        {
            _pageFactory.RequisitionsEntryPage.CopyRequisition();
            _pageFactory.RequisitionsEntryPage.ValidateRequisitionRowisCopied();
            _pageFactory.RequisitionsEntryPage.DeleteRequisition();
            _pageFactory.RequisitionsEntryPage.ValidateDeleteRequisition();
            _pageFactory.RequisitionsEntryPage.ParkRequisition();
            _pageFactory.RequisitionsEntryPage.ValidateRequisitionLineStatus(JobStatus.Parked);
            _pageFactory.RequisitionsEntryPage.ResetRequisition();
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.RequisitionsEntryPage.ValidateRequisitionLineStatus(JobStatus.Active);
            return true;
        }

        public string UpdateRequisitionValue(string category, RequisitionEntryData requisitionEntryData)
        {
            _pageFactory.Browser.SwitchToFrame();
            var price = RandomUtils.RandomNumeric(0, 99).ToString();
            if (category == RequisitionCategory.Price.ToStringValue())
            {
                _pageFactory.RequisitionsEntryPage.price.ClickElement();
                _pageFactory.Browser.SwitchToFrame();
                _pageFactory.RequisitionsEntryPage.EnterPrice(price);
            }
            else if (category == RequisitionCategory.PriceAndCostc.ToStringValue())
            {
                _pageFactory.RequisitionsEntryPage.price.ClickElement();
                _pageFactory.Browser.SwitchToFrame();
                _pageFactory.RequisitionsEntryPage.EnterPrice(price);
            }
            else
            {
                _pageFactory.RequisitionsEntryPage.price.ClickElement();
                _pageFactory.Browser.SwitchToFrame();
                _pageFactory.RequisitionsEntryPage.EnterPrice(price);
                _pageFactory.RequisitionsEntryPage.EnterProductCode(requisitionEntryData.ChangedProductCode);
                _pageFactory.RequisitionsEntryPage.EnterProject(requisitionEntryData.Project, requisitionEntryData.IsManipulateRequisitionLine, requisitionEntryData.Client);
            }
            _pageFactory.CommonPage.AddDocument();
            _pageFactory.CommonPage.CloseAddDocumentWindow();
            _pageFactory.CommonPage.Save(true);
            _pageFactory.CommonPage.Yes();
            return price;
        }

        public void ValidateRequistionValueIsUpdated(string price)
        {
            _pageFactory.Browser.SwitchToFrame();
            var updatedPrice = _pageFactory.RequisitionsEntryPage.priceInput.GetAtrributeValue();
            Assert.IsTrue(updatedPrice.Contains(price), "updated price is " + updatedPrice + " is not updated with value " + price);
        }

        public bool CompleteWorkflow(string requisitionNumber, string clientType, bool isRequisitionUpdated = false)
        {
            _pageFactory.EnquiryRequistionPage.OpenWorkFlowEnquiryRequisition();
            _pageFactory.EnquiryRequistionPage.SearchRequisitionOnWorkFlowEnquiryPage(requisitionNumber, 2);
            if (isRequisitionUpdated)
                _pageFactory.EnquiryRequistionPage.WaitTaskOwnerIsBlank(requisitionNumber, 2);
            var ownerUserName = _pageFactory.EnquiryRequistionPage.GetRequisitionTaskOwnerDetails(requisitionNumber, 2);
            _pageFactory.EnquiryRequistionPage.ValidateStatusInWorkFlow(requisitionNumber, WorkFlowSteps.ApproveRejectOverspendAgainstBudget.ToStringValue(), frameNo: 2);
            _pageFactory.EnquiryRequistionPage.workFlowStatus.ClickElement();
            _pageFactory.MapPage.ValidateApprovalState(out ownerUserName);
            var previousTaskOwner = ownerUserName;
            _pageFactory.TaskPage.ApproveTask(ownerUserName, requisitionNumber, clientType);
            _pageFactory.EnquiryRequistionPage.OpenWorkFlowEnquiryRequisition();
            _pageFactory.EnquiryRequistionPage.SearchRequisitionOnWorkFlowEnquiryPage(requisitionNumber, 1);
            _pageFactory.EnquiryRequistionPage.workFlowStatus.ClickElement();
            _pageFactory.MapPage.ValidateApprovalState(out ownerUserName);
            _pageFactory.MapPage.ValidateApprovalStateIsFinished();
            _pageFactory.CommonPage.Back();
            _pageFactory.Browser.SwitchToFrame();
            if (ownerUserName.Length < 4)
            {
                ownerUserName = _pageFactory.EnquiryRequistionPage.GetTheTaskOwnerNameInOnClickMethod(requisitionNumber, previousTaskOwner, 1);
            }
            _pageFactory.TaskPage.ApproveTask(ownerUserName, requisitionNumber, clientType);
            _pageFactory.EnquiryRequistionPage.OpenWorkFlowEnquiryRequisition();
            _pageFactory.EnquiryRequistionPage.SearchRequisitionOnWorkFlowEnquiryPage(requisitionNumber, 1);
            _pageFactory.EnquiryRequistionPage.ValidateStatusInWorkFlow(requisitionNumber, WorkFlowStatus.Finished.ToString(), timeout: Constants.VeryLongWait);
            _pageFactory.WorkFlowCommonPage.linkworkflowStatus.ClickElement();
            if (!isRequisitionUpdated)
                _pageFactory.MapPage.ValidateAllTaskAreCompletedOnMap();
            return true;
        }

        public bool CompleteFirstLevelApproval(string requisitionNumber, string clientType)
        {
            _pageFactory.EnquiryRequistionPage.OpenWorkFlowEnquiryRequisition();
            _pageFactory.EnquiryRequistionPage.SearchRequisitionOnWorkFlowEnquiryPage(requisitionNumber, 2);
            var ownerUserName = _pageFactory.EnquiryRequistionPage.GetRequisitionTaskOwnerDetails(requisitionNumber, frameNo: 2);
            _pageFactory.WorkFlowCommonPage.linkworkflowStatus.ClickElement();
            _pageFactory.MapPage.ValidateApprovalState(out ownerUserName);
            _pageFactory.TaskPage.ApproveTask(ownerUserName, requisitionNumber, clientType);
            return true;
        }

        public void GetRequisitionDetailsOnOwnRequisitionPage(string requisitionNumber)
        {
            _pageFactory.EnquiryRequistionPage.OpenOwnRequisition();
            _pageFactory.EnquiryRequistionPage.FilterRequisitionOwnRequisitionPage(requisitionNumber);
        }

        public string ValidatePurchaseOrderIsGenerated()
        {
            var purchaseorderNumber = _pageFactory.EnquiryRequistionPage.ValidatePurchaseOrderIsGenerated();
            return purchaseorderNumber;
        }

        public void ValidateWorkFlowStatusIsFinishedOnOwnRequisition()
        {
            Assert.IsTrue(_pageFactory.EnquiryRequistionPage.workflowStatusOnOwnRequistion.Text.Contains(WorkFlowStatus.Finished.ToString()), "Workflow status is not finished");
        }

        public void ValidateSearchRequisitionDetails(string requisitionNumber, string price)
        {
            _pageFactory.EnquiryRequistionPage.ValidateRequisitionRow();

            Assert.IsTrue(_pageFactory.EnquiryRequistionPage.workflowStatusOnOwnRequistion.Text.Contains(WorkFlowStatus.Finished.ToString()), "Workflow status is not finished");
            Assert.IsTrue(_pageFactory.EnquiryRequistionPage.requisition.Text.Contains(requisitionNumber), _pageFactory.EnquiryRequistionPage.requisition.Text + " requsition is not present");
            Assert.IsTrue(!String.IsNullOrEmpty(_pageFactory.EnquiryRequistionPage.product.Text), _pageFactory.EnquiryRequistionPage.product.Text + " product description is blank");
            Assert.IsTrue(!String.IsNullOrEmpty(_pageFactory.EnquiryRequistionPage.supplierId.Text), _pageFactory.EnquiryRequistionPage.supplierId.Text + "supplier id is blank");
            _pageFactory.EnquiryRequistionPage.ValidateQuantityAndAmount(price);
        }

        public void ValidatePurchaseOrderStatusIsOrdered(string client, RequisitionEntryData requisitionEntryData)
        {
            bool isOrdered = false;

            var result = Waiter.SpinWait(() =>
           {
               _pageFactory.Browser.SwitchToFrame();
               _pageFactory.EnquiryRequistionPage.purchaseOrder.ClickElement();
               _pageFactory.Browser.SwitchToFrame(index: 2);
               if (_pageFactory.EnquiryRequistionPage.purchaseOrderStatus.Text == PurshaseOrderStatus.Ordered.ToString())
               {
                   isOrdered = true;
               }
               else
               {
                   _pageFactory.CommonPage.Back();
                   _pageFactory.Browser.SwitchToFrame();
               }
               return isOrdered == true;
           }
           , TimeSpan.FromMinutes(7));

            Assert.IsTrue(result, "Purchase order is not updated as ordered");
            _pageFactory.CommonPage.Back();
            _pageFactory.Browser.SwitchToFrame();
        }

        public void ClickSaveWithoutEnterAnyDetailsInRequsitionEntry()
        {
            _pageFactory.RequisitionsEntryPage.OpenRequisitionEntry();
            _pageFactory.CommonPage.Save();
        }

        //in this method we will verify all the error message when the mandatory fields are blank
        public void ValidateErrorMessage(RequisitionEntryData requisitionEntryData)
        {
            _module.Common.ValidateErrorMessageInPopUp(Messages.errorMessageChangesNotSaved);
            _module.Common.ValidateErrorMessages(Messages.errorMessageSupplierIsBlank);
            _pageFactory.RequisitionsEntryPage.SelectSupplier(requisitionEntryData.Supplier);

            _pageFactory.CommonPage.Add();
            _pageFactory.CommonPage.Save();

            _module.Common.ValidateErrorMessageInPopUp(Messages.errorMessageChangesNotSaved);
            _pageFactory.CommonPage.openErrorMessage.Click();
            _module.Common.ValidateErrorMessages(Messages.errorMessagePriceIsBlank);
            _module.Common.ValidateErrorMessages(Messages.errorMessageQuantityIsBlank);

            _pageFactory.RequisitionsEntryPage.EnterProductCode(requisitionEntryData.ProductCode);
            _pageFactory.RequisitionsEntryPage.EnterPrice(requisitionEntryData.Price);

            _pageFactory.CommonPage.Save();

            _module.Common.ValidateErrorMessageInPopUp(Messages.errorMessageChangesNotSaved);
            _pageFactory.CommonPage.openErrorMessage.Click();
            _module.Common.ValidateError1Messages(Messages.errorMessageProjectIsBlank, Messages.errorMessageCat2IsBlank);

            _pageFactory.RequisitionsEntryPage.ClearProductCode();
            _pageFactory.RequisitionsEntryPage.ClearProductCode();
            _pageFactory.CommonPage.openErrorMessage.Click();
            _module.Common.ValidateErrorMessages(Messages.errorMessageProductIsBlank);
        }

        //public void ActivateAutomationJobAndDeactivateOriginalJobPO()
        //{ _sqlFuntions.ActivateAutomationJobAndDeactivateOriginalJobPO(); }

        //public void ActivateOriginalJobAndDeactivateAutomationJobPO()
        //{ _sqlFuntions.ActivateOriginalJobAndDeactivateAutomationJobPO(); }
    }
}