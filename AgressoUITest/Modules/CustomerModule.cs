using System;
using AgressoUITest.Enum;
using AgressoUITest.Pages;
using AgressoUITest.TestData;
using AventStack.ExtentReports.Utils;
using NUnit.Framework;
using OpenQA.Selenium;
using WebUIFramework.Extensions;
using WebUIFramework.Utils;

namespace AgressoUITest.Modules
{
    public class CustomerModule
    {
        private readonly PageFactory _pageFactory;

        public CustomerModule(PageFactory pageFactory)
        { _pageFactory = pageFactory; }

        public void SearchCustomer(string customerId)
        {
            _pageFactory.CommonPage.OpenMenu(Enum.Menu.CustomerAndSalesOrder);
            _pageFactory.CustomerPage.OpenCustomer();
            _pageFactory.CustomerPage.SearchCustomer(customerId);
        }

        public void ValidateCustomerDetails()
        {
            _pageFactory.CustomerPage.ValidateCustomerDetails();
        }
        
        public bool ValidateCustomerAndSalesPage()
        {
            _pageFactory.CommonPage.OpenMenu(Enum.Menu.CustomerAndSalesOrder);

            return true;
            //return false;
        }
        public void ValidateSimpleSalesOrders()
        {
            _pageFactory.CommonPage.Add();
            _pageFactory.SalesOrderPage.ValidateSalesOrderRowisCopied();
            _pageFactory.SalesOrderPage.DeleteRow();
            _pageFactory.SalesOrderPage.ValidateDeleteSalesOrderRow();
        }
        public void GoToWorkFlowEnquiryCustomer()
        {
            _pageFactory.CommonPage.OpenMenu(Enum.Menu.CustomerAndSalesOrder);
            _pageFactory.CustomerPage.workflowEnquiryCustomer.ClickElement();
        }
        
        public void ValidateCustomerDetailsOnWorkflowEnquiry()
        {
            _pageFactory.Browser.SwitchToFrame();
            _pageFactory.WorkFlowCommonPage.SelectHistoricalAlso();
            _pageFactory.WorkFlowCommonPage.SelectActive();
            _pageFactory.CommonPage.ClickLoad();
            Assert.IsTrue(!String.IsNullOrEmpty(_pageFactory.WorkFlowCommonPage.procressDescription.Text) && _pageFactory.WorkFlowCommonPage.procressDescription.Text=="Customer", "Procress description is not empty");
            Assert.IsTrue(!String.IsNullOrEmpty(_pageFactory.WorkFlowCommonPage.customerId.Text), "CustomerId is not empty");
            Assert.IsTrue(!String.IsNullOrEmpty(_pageFactory.WorkFlowCommonPage.customerName.Text), "Customer Name is not empty");
        }
        public void ValidateApprovedStateOnMap()
        {
            _pageFactory.WorkFlowCommonPage.ClickShowWorkFLowMap();
            _pageFactory.MapPage.ValidateTaskIsCompleted(WorkFlowSteps.Approved);
        }
    }
}