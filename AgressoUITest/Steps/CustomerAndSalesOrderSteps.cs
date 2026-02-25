using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.Modules;
using AgressoUITest.Pages;
using AgressoUITest.TestData;
using AgressoUITest.UserMessages;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TechTalk.SpecFlow;
using WebUIFramework.Utils;

namespace AgressoUITest.Steps
{
    [Binding]
    public class CustomerAndSalesOrderSteps : BaseStep
    {
        public SalesOrderData _salesOrderData;
        private readonly Module _module;

        public CustomerAndSalesOrderSteps(ScenarioContext scenarioContext, Module module, SalesOrderData salesOrderData) : base(scenarioContext)
        {
            _module = module;
            _salesOrderData = salesOrderData.SalesOrderModel(ScenarioContext["ClientType"] as string);
        }

        [When(@"user create a sales order with necessary details")]
        public void WhenUserCreateASalesOrderWithNecessaryDetails()
        {
            ScenarioContext["SalesOrderData"] = _module.SalesOrder.CreateSalesOrder(_salesOrderData, false);
            var salesOrderData = ScenarioContext["SalesOrderData"] as SalesOrderData;
            ScenarioContext["OrderNo"] = salesOrderData.OrderNo;
        }

        [Then(@"the sales order should be successfully created")]
        public void ThenTheSalesOrderShouldBeSuccessfullyCreated()
        {
            _module.Common.ValidateSuccessBody(Messages.salesOrderSuccessfullyCreated, true);
            _module.Common.CloseWindow();

        }

        [When(@"I complete the workflow for the sales order")]
        public void WhenICompleteTheWorkflowForTheSalesOrder()
        {
            ScenarioContext["isWorkFlowFinished"] = _module.SalesOrder.CompleteSalesOrderWorkFlow(ScenarioContext["OrderNo"].ToString(), ScenarioContext["ClientType"].ToString());
        }

        [When(@"I open the sales order")]
        public void WhenIOpenTheSalesOrder()
        {
            _module.Common.ValueLookUp(ScenarioContext["OrderNo"] as string, Enum.Menu.CustomerAndSalesOrder);
        }

        [Then(@"verify the customer and sales order details")]
        public void ThenVerifyTheCustomerAndSalesOrderDetails()
        {
            _module.SalesOrder.ValidateSalesOrderDetails(ScenarioContext["SalesOrderData"] as SalesOrderData);
        }

        [When(@"User selects customer through lookup")]
        public void WhenUserSelectsCustomerThroughLookup()
        {
            _module.Customer.SearchCustomer(_salesOrderData.Customer);
        }

        [Then(@"User should verify customer details")]
        public void ThenUserShouldVerifyCustomerDetails()
        {
            _module.Customer.ValidateCustomerDetails();
        }
        [When(@"User navigates to Customer and Sales")]
        public void WhenUserNavigatesToCustomerAndSales()
        {
            ScenarioContext["isUserOnCustomerAndSalesTab"] = _module.Customer.ValidateCustomerAndSalesPage();
        }

        [Then(@"User should verify Customer Information and Sales Order tab")]
        public void ThenUserShouldVerifyCustomerInformationAndSalesOrderTab()
        {
            Assert.IsTrue((bool)ScenarioContext["isUserOnCustomerAndSalesTab"] == true, "User is not on Customer and Sales tab");
        }

        [When(@"User fills in necessary details")]
        public void WhenUserFillsInNecessaryDetails()
        {
            ScenarioContext["SalesOrderData"] = _module.SalesOrder.CreateSalesOrder(_salesOrderData,isNotCreateOrder: true);
        }

        [Then(@"User should verify Simple Sales Orders screen details")]
        public void ThenUserShouldVerifySimpleSalesOrdersScreenDetails()
        {
            _module.Customer.ValidateSimpleSalesOrders();
            _module.SalesOrder.ValidateSalesOrderDetails(ScenarioContext["SalesOrderData"] as SalesOrderData);
        }

        [When(@"I reject the workflow for the sales order")]
        public void WhenIRejectTheWorkflowForTheSalesOrder()
        {
            ScenarioContext["isWorkFlowRejected"] = _module.SalesOrder.RejectSalesOrder(ScenarioContext["OrderNo"].ToString(), ScenarioContext["ClientType"].ToString());
        }
        [When(@"user create a sales order with illegal tax code")]
        public void WhenUserCreateASalesOrderWithIllegalTaxCode()
        {
            _module.SalesOrder.CreateSalesOrder(_salesOrderData,illLegalTaxCode: true);
        }

        [Then(@"verify user should receive error under Tax Code")]
        public void ThenVerifyUserShouldReceiveErrorUnderTaxCode()
        {
            _module.Common.OpenBottomErrorMessages();
            _module.Common.ValidateErrorMessages(SalesOrders.IllegalTaxCodeIsNotCorrect.ToStringValue(), SalesOrders.IllegalTaxCodeMessage.ToStringValue());

        }
        [When(@"User goto Customer and sales >> Customer information >> Workflow enquiry-Customer\.")]
        public void WhenUserGotoCustomerAndSalesCustomerInformationWorkflowEnquiry_Customer_()
        {
            _module.Customer.GoToWorkFlowEnquiryCustomer();
        }

        [Then(@"Verify customer details on workflow page")]
        public void ThenVerifyCustomerDetailsOnWorkflowPage()
        {
            _module.Customer.ValidateCustomerDetailsOnWorkflowEnquiry();
        }

        [Then(@"Verify details on map corresponding to any customer")]
        public void ThenVerifyDetailsOnMapCorrespondingToAnyCustomer()
        {
            _module.Customer.ValidateApprovedStateOnMap();
        }

    }
}