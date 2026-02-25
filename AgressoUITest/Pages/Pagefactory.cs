using OpenQA.Selenium;
using WebUIFramework.BrowserUtil;
using WebUIFramework.PageBase;

namespace AgressoUITest.Pages
{
    public class PageFactory
    {
        public PageBase _pagebase;

        public PageFactory(IWebDriver webDriver)
        {
            _pagebase = new PageBase(webDriver);
            Browser = new Browser(webDriver);
        }

        public Browser Browser { get; }

        public ExpensePage ExpensePage => _pagebase.GetPage<ExpensePage>();
        public CommonPage CommonPage => _pagebase.GetPage<CommonPage>();
        public TaskPage TaskPage => _pagebase.GetPage<TaskPage>();
        public RequisitionsEntryPage RequisitionsEntryPage => _pagebase.GetPage<RequisitionsEntryPage>();
        public EnquiryRequistionPage EnquiryRequistionPage => _pagebase.GetPage<EnquiryRequistionPage>();
        public GoodRecievedPage GoodRecievedPage => _pagebase.GetPage<GoodRecievedPage>();
        public MapPage MapPage => _pagebase.GetPage<MapPage>();
        public SalesOrderPage SalesOrderPage => _pagebase.GetPage<SalesOrderPage>();
        public SuppliersPage SuppliersPage => _pagebase.GetPage<SuppliersPage>();
        public CustomerPage CustomerPage => _pagebase.GetPage<CustomerPage>();

        public BankDetailsPage BankDetailsPage => _pagebase.GetPage<BankDetailsPage>();

        public WorkFlowCommonPage WorkFlowCommonPage => _pagebase.GetPage<WorkFlowCommonPage>();
        public NewUserPage NewUserPage => _pagebase.GetPage<NewUserPage>();

        public YourEmplomentPage YourEmplomentPage => _pagebase.GetPage<YourEmplomentPage>();
        public UserMenuPage UserMenuPage => _pagebase.GetPage<UserMenuPage>();

        public EventAndReportPage EventAndReportPage => _pagebase.GetPage<EventAndReportPage>();
    }
}