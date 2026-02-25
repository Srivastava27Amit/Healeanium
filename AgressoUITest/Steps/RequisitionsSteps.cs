using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.Modules;
using AgressoUITest.Pages;
using AgressoUITest.TestData;
using AgressoUITest.UserMessages;
using NUnit.Framework;
using System;
using System.Threading;
using TechTalk.SpecFlow;
using WebUIFramework.Utils;

namespace AgressoUITest.Steps
{
    [Binding]
    public class RequisitionsSteps : BaseStep
    {
        public RequisitionEntryData _requisitionEntryData;
        private readonly Module _module;
        private readonly PageFactory _pageFactory;

        public RequisitionsSteps(ScenarioContext scenarioContext, Module module, RequisitionEntryData requisitionEntryData, PageFactory pageFactory) : base(scenarioContext)
        {
            _module = module;
            _pageFactory = pageFactory;
            _requisitionEntryData = requisitionEntryData.RequisitionEntryModel(ScenarioContext["ClientType"] as string);
        }

        [Given(@"User change the schedule time of original print out report job")]
        public void GivenUserChangeTheScheduleTimeOfOriginalPrintOutReportJob()
        {
            _pageFactory.EventAndReportPage.ScheduleJob(_requisitionEntryData.JobId, "1");
        }

        [When(@"user create a requisition entry with necessary details")]
        public void WhenUserCreateARequisitionEntryWithNecessaryDetails()
        {
            ScenarioContext["Price"] = _requisitionEntryData.Price = RandomUtils.RandomizeNumericString(3) + _module.Common.AppendDecimalAndZero();
            ScenarioContext["RequisitionNumber"] = _module.Requisition.CreateRequisitionEntry(_requisitionEntryData);
        }

        [When(@"User create the requisition entry with all details")]
        public void WhenUserCreateTheRequisitionEntryWithAllDetails()
        {
            ScenarioContext["isAllDetailsAdded"] = _module.Requisition.AddRequisitionEntryDetails(_requisitionEntryData);
        }

        [When(@"user create the requisition entry with all details without adding scanned doc")]
        public void WhenUserCreateTheRequisitionEntryWithAllDetailsWithoutAddingScannedDoc()
        {
            ScenarioContext["isAllDetailsAdded"] = _module.Requisition.AddRequisitionEntryDetails(_requisitionEntryData);
            _requisitionEntryData.IsDocumentAttached = false;
            ScenarioContext["RequisitionNumber"] = _module.Requisition.AddGAAnalysisAndSaveRequisition(_requisitionEntryData);
        }

        [Then(@"the requisition entry should be successfully created")]
        public void ThenTheRequisitionEntryShouldBeSuccessfullyCreated()
        {
            _module.Common.ValidateSuccessBody(Messages.requisitionIsSuccessfullyCreated, true);
        }

        [When(@"I complete the workflow for the requisition")]
        public void WhenICompleteTheWorkflowForTheRequisition()
        {
            ScenarioContext["isWorkFlowFinished"] = _module.Requisition.CompleteWorkflow(ScenarioContext["RequisitionNumber"] as string, ScenarioContext["ClientType"].ToString());
        }

        [Then(@"workflow should be finished successfully")]
        public void ThenWorkflowShouldBeFinishedSuccessfully()
        {
            //Assert.IsTrue((bool)ScenarioContext["isWorkFlowFinished"] == true, "Workflow status is not finished");
            //_module.Common.CloseWindow();
        }

        [When(@"I navigate to the own requisition page and check the purchase order number")]
        public void WhenINavigateToTheOwnRequisitionPageAndCheckThePurchaseOrderNumber()
        {
            _module.Requisition.GetRequisitionDetailsOnOwnRequisitionPage(ScenarioContext["RequisitionNumber"] as string);
        }

        [Then(@"the purchase order number should be generated, and the status of the purchase order should be ordered\.")]
        public void ThenThePurchaseOrderNumberShouldBeGeneratedAndTheStatusOfThePurchaseOrderShouldBeOrdered_()
        {
            ScenarioContext["PurchaseOrder"] = _module.Requisition.ValidatePurchaseOrderIsGenerated();
            _module.Requisition.ValidateWorkFlowStatusIsFinishedOnOwnRequisition();
            //it would use in next test case
            _module.Requisition.ValidatePurchaseOrderStatusIsOrdered(ScenarioContext["ClientType"] as string, _requisitionEntryData);
        }

        [Then(@"I validate the searched requisition details")]
        public void ThenIValidateTheSearchedRequisitionDetails()
        {
            _module.Requisition.ValidateSearchRequisitionDetails(ScenarioContext["RequisitionNumber"].ToString(), ScenarioContext["Price"] as string);
        }

        [Then(@"all requisition details should be added successfully")]
        public void ThenAllRequisitionDetailsShouldBeAddedSuccessfully()
        {
            Assert.IsTrue(Convert.ToBoolean(ScenarioContext["isAllDetailsAdded"]),
                "All requisition details are not successfully added");
        }

        [When(@"the user performs the following actions on the requisition line:add,delete,copy,park and reset")]
        public void WhenTheUserPerformsTheFollowingActionsOnTheRequisitionLineAddDeleteCopyParkAndReset()
        {
            ScenarioContext["isManipulationRequisitionStatus"] = _module.Requisition.ManipulateRequisitionLine();
        }

        [Then(@"the adhoc actions on the requisition line should be executed successfully")]
        public void ThenTheAdhocActionsOnTheRequisitionLineShouldBeExecutedSuccessfully()
        {
            Assert.IsTrue(Convert.ToBoolean(ScenarioContext["isManipulationRequisitionStatus"]),
                "Requisition line manipulation action are not successfully executed");
        }

        [When(@"I add the GL analysis per line item and save the requistion")]
        public void WhenIAddTheGLAnalysisPerLineItemAndSaveTheRequistion()
        {
            _requisitionEntryData.IsManipulateRequisitionLine = true;
            _module.Requisition.AddGAAnalysisAndSaveRequisition(_requisitionEntryData);
        }

        [When(@"finance approver approves the requistion")]
        public void WhenFinanceApproverApprovesTheRequistion()
        {
            ScenarioContext["IsApproved"] = _module.Requisition.CompleteFirstLevelApproval(ScenarioContext["RequisitionNumber"] as string, ScenarioContext["ClientType"].ToString());
        }

        [Then(@"requistion should be approved successfully")]
        public void ThenRequistionShouldBeApprovedSuccessfully()
        {
            Assert.IsTrue(Convert.ToBoolean(ScenarioContext["IsApproved"]),
                "requsition is not approved");
        }

        [When(@"requisition initiator amend the ""([^""]*)"" value of new requistion which is in progress")]
        public void WhenRequisitionInitiatorAmendTheValueOfNewRequistionWhichIsInProgress(string category)
        {
            var requisitionNumber = ScenarioContext["RequisitionNumber"] as string;
            _module.Common.ValueLookUp(requisitionNumber, Menu.Procurement);
            ScenarioContext["Price"] = _module.Requisition.UpdateRequisitionValue(category, _requisitionEntryData);
        }

        [Then(@"validate user is able to amend the values")]
        public void ThenValidateUserIsAbleToAmendTheValues()
        {
            _module.Requisition.ValidateRequistionValueIsUpdated(ScenarioContext["Price"] as string);
        }

        [When(@"we approve the requisition with approver x and approver (.*)x")]
        public void WhenWeApproveTheRequisitionWithApproverXAndApproverX(int secondAppprover)
        {
            ScenarioContext["isWorkFlowFinished"] = _module.Requisition.CompleteWorkflow(ScenarioContext["RequisitionNumber"] as string, ScenarioContext["ClientType"].ToString(), isRequisitionUpdated: true);
        }

        [Then(@"user get the notification '([^']*)'")]
        public void ThenUserGetTheNotification(string notification)
        {
            Assert.IsTrue(_module.Common.WaitUntilTaskIsPresent(Tasks.AttachMissingRequisitionAttachmentOrderNo, ScenarioContext["RequisitionNumber"].ToString()), notification + "  Task is not found");
            _module.Common.SelectTask(ScenarioContext["RequisitionNumber"].ToString());
        }

        [When(@"user upload the scanned document again")]
        public void WhenUserUploadTheScannedDocumentAgain()
        {
            Thread.Sleep(2000);
            _module.Common.CloseWindow();
            _module.Common.AddDocument();
        }

        [Then(@"user should be able to upload files")]
        public void ThenUserShouldBeAbleToUploadFiles()
        {
            // adding this wait to avoid the error 'connect system administration'
            System.Threading.Thread.Sleep(3000);
            _pageFactory.RequisitionsEntryPage.ReSubmitRequisition();
            _module.Common.ValidateSuccessBody(Messages.requestIsSuccessfullyProcessed);
        }

        [When(@"User clicks on Save without filling any details in request entry page")]
        public void WhenUserClicksOnSaveWithoutFillingAnyDetailsInRequestEntryPage()
        {
            _module.Requisition.ClickSaveWithoutEnterAnyDetailsInRequsitionEntry();
        }

        [Then(@"User should receives the error messages")]
        public void ThenUserShouldReceivesTheErrorMessages()
        {
            _module.Requisition.ValidateErrorMessage(_requisitionEntryData);
        }

        [AfterScenario("E2ERequisitionET", "E2ERequisitionEH", Order = 0)]
        public void ChangeReportPrintOutScheduledTime()
        {
            var client = (ScenarioContext["ClientType"].ToString());
            if (client != ClientType.EA.ToString())
            {
                _pageFactory.CommonPage.Close();
                _pageFactory.CommonPage.ClosePopup();
                if (_pageFactory.CommonPage.ValidateUserNameExist())
                    _pageFactory.CommonPage.Login(ApplicationConfiguration.AppUserName, client: client);
                _pageFactory.EventAndReportPage.ScheduleJob(_requisitionEntryData.JobId);
            }
        }
    }
}