using AgressoUITest.Enum;
using AgressoUITest.Pages;
using AgressoUITest.TestData;
using NUnit.Framework;
using System.IO;
using System;
using System.Linq;
using System.Transactions;
using WebUIFramework.BrowserUtil;
using WebUIFramework.Extensions;
using WebUIFramework.Utils;
using AgressoUITest.UserMessages;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AgressoUITest.Modules
{
    public class SalesOrderModule
    {
        private readonly PageFactory _pageFactory;

        //It is set for temporary purpose because password gets changed,this user password does not  get changed.
        private readonly string approverName = "MARTAJ";

        public SalesOrderModule(PageFactory pageFactory)
        {
            _pageFactory = pageFactory;
        }

        public SalesOrderData CreateSalesOrder(SalesOrderData salesOrderData, bool illLegalTaxCode=false,bool isNotCreateOrder=false)
        {
            _pageFactory.SalesOrderPage.OpenSalesOrder();
            _pageFactory.SalesOrderPage.EnterCustomer(salesOrderData.Customer);
            _pageFactory.SalesOrderPage.EnterExternelReference(salesOrderData.ExternalReference);
            _pageFactory.CommonPage.Add();
            _pageFactory.SalesOrderPage.EnterProductCode(salesOrderData.ProductCode);
            var price = RandomUtils.RandomNumeric(0, 99).ToString();
            _pageFactory.SalesOrderPage.EnterAmount(price);
            salesOrderData.Price = price;
            if (illLegalTaxCode)
            { _pageFactory.SalesOrderPage.EnterTaxCode(salesOrderData.IllegalTaxCode, illLegalTaxCode);
                _pageFactory.CommonPage.Save();
                return null;
            }
                
            else
            { _pageFactory.SalesOrderPage.EnterTaxCode(salesOrderData.TaxCode,false); }
                
            if (isNotCreateOrder == true)
            {
                return salesOrderData;
            }
            else
            {
                _pageFactory.CommonPage.Save();
                salesOrderData.OrderNo = _pageFactory.CommonPage.GetTaskNumber();
                return salesOrderData;
            }
        }

        public bool CompleteSalesOrderWorkFlow(string orderNo, string clientType)
        {
            string ownerName;
            _pageFactory.SalesOrderPage.GetOrder(orderNo);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultExist();

            Assert.IsTrue(_pageFactory.WorkFlowCommonPage.GetLinkProcessStep().Contains(WorkFlowSteps.ApproveSalesOrder.ToStringValue()), _pageFactory.WorkFlowCommonPage.GetLinkProcessStep() + "is not expected step " + WorkFlowSteps.ApproveSalesOrder.ToStringValue());

            _pageFactory.WorkFlowCommonPage.linkworkflowStatus.ClickElement();
            _pageFactory.MapPage.ValidateApprovalState(out ownerName);
            //It is set for temporary purpose because password gets changed,this user password does not  get changed.
            _pageFactory.TaskPage.ApproveTask(approverName, orderNo, clientType);
            _pageFactory.SalesOrderPage.GetOrder(orderNo);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultExist();
            _pageFactory.WorkFlowCommonPage.ValidateTextInWorkFlow(WorkFlowStatus.Finished.ToString());
            return true;
        }

        public void ValidateSalesOrderDetails(SalesOrderData salesOrderData)
        {
                var customer = _pageFactory.SalesOrderPage.customer.GetAtrributeValue();
                Assert.IsTrue(customer == salesOrderData.Customer, customer + " is not as expected " + salesOrderData.Customer);
                var externalReference = _pageFactory.SalesOrderPage.externalReference.GetAtrributeValue();
                Assert.IsTrue(externalReference == salesOrderData.ExternalReference, customer + " is not as expected " + salesOrderData.ExternalReference);
                _pageFactory.CommonPage.GetAnyElementByText(salesOrderData.ProductCode).ClickElement();
                _pageFactory.Browser.SwitchToFrame();
                var price = _pageFactory.CommonPage.GetAnyElementByText(salesOrderData.Price + ".00").Text;
                Assert.IsTrue(price.Contains(salesOrderData.Price + ".00"), price + " is not as expected " + salesOrderData.Price);

                _pageFactory.SalesOrderPage.ValidateOrderDetails(salesOrderData.TaxCode);
                _pageFactory.SalesOrderPage.ValidateOrderDetails(salesOrderData.ProductCode);
        }

        public bool RejectSalesOrder(string orderNo, string clientType)
        {
            string ownerName;
            _pageFactory.SalesOrderPage.GetOrder(orderNo);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultExist();

            Assert.IsTrue(_pageFactory.WorkFlowCommonPage.GetLinkProcessStep().Contains(WorkFlowSteps.ApproveSalesOrder.ToStringValue()), _pageFactory.WorkFlowCommonPage.GetLinkProcessStep() + "is not expected step " + WorkFlowSteps.ApproveSalesOrder.ToStringValue());

            _pageFactory.WorkFlowCommonPage.linkworkflowStatus.ClickElement();
            _pageFactory.MapPage.ValidateApprovalState(out ownerName);

            _pageFactory.TaskPage.RejectTask(approverName, orderNo, clientType);
            _pageFactory.SalesOrderPage.GetOrder(orderNo);
            _pageFactory.WorkFlowCommonPage.ValidateSearchResultExist();
            return true;
        }
    }
}