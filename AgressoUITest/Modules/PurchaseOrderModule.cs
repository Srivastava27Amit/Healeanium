using AgressoUITest.Pages;
using System;
using WebUIFramework.Utils;

namespace AgressoUITest.Modules
{
    public class PurchaseOrderModule
    {
        public readonly PageFactory _pageFactory;

        public PurchaseOrderModule(PageFactory pageFactory)
        { _pageFactory = pageFactory; }

        public void GenerateReciept(string orderNo, string amount, bool isGoodReciept = true)
        {
            _pageFactory.GoodRecievedPage.OpenGoodRecieved();
            if (isGoodReciept)
            {
                _pageFactory.GoodRecievedPage.OpenGoodReciept();
            }
            else
            {
                _pageFactory.GoodRecievedPage.OpenGoodReturn();
            }
            _pageFactory.GoodRecievedPage.EnterOrderNo(orderNo);
            _pageFactory.CommonPage.EnterDeliveryDate(_pageFactory.CommonPage._deliveryDateInput, DateTime.Now.AddDays(1).ToDateFormat(DateUtility.DateFormat.DDMMYYYY));
            _pageFactory.CommonPage.EnterAmount(_pageFactory.GoodRecievedPage.amount, amount);
            _pageFactory.CommonPage.Save(true);
        }

        public void EnterAmount(string orderNo, string amount)
        {
            _pageFactory.GoodRecievedPage.EnterOrderNo(orderNo);
            _pageFactory.CommonPage.EnterAmount(_pageFactory.GoodRecievedPage.amount, amount);
            _pageFactory.CommonPage.Save();
        }
    }
}