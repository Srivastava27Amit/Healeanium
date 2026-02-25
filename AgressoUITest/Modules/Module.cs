using AgressoUITest.Pages;

namespace AgressoUITest.Modules
{
    public class Module
    {
        private readonly PageFactory _pageFactory;

        public Module(PageFactory pageFactory)
        {
            _pageFactory = pageFactory;
        }

        public CommonModule Common => new CommonModule(_pageFactory);
        public SalesOrderModule SalesOrder => new SalesOrderModule(_pageFactory);
        public ExpenseModule Expense => new ExpenseModule(_pageFactory);
        public RequisitionModule Requisition => new RequisitionModule(_pageFactory, new Module(_pageFactory));
        public PurchaseOrderModule PurchaseOrder => new PurchaseOrderModule(_pageFactory);
        public SuppliersModule Suppliers => new SuppliersModule(_pageFactory);
        public CustomerModule Customer => new CustomerModule(_pageFactory);
        public FormsModule Forms => new FormsModule(_pageFactory, new Module(_pageFactory));
    }
}