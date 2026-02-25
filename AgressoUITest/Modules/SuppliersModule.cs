using AgressoUITest.Pages;
using AgressoUITest.TestData.EA;
using System;

namespace AgressoUITest.Modules
{
    public class SuppliersModule
    {
        private readonly PageFactory _pageFactory;

        public SuppliersModule(PageFactory pageFactory)
        {
            _pageFactory = pageFactory;
        }

        public void OpenSuppliers()
        {
            try
            {
                _pageFactory.SuppliersPage.OpenSuppliers();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An exception occurred while opening suppliers: {ex.Message}");
            }
        }

        public bool SearchForSupplier(SupplierData supplierData)
        {
            _pageFactory.SuppliersPage.SearchSuppliers(supplierData.SupplierDataModel.SupplierIDs, supplierData.SupplierDataModel.WarningSupplierIDs);
            return true;
        }

        public void CheckIfSupplierDetailsAreFilled()
        {
            _pageFactory.SuppliersPage.ValidateSupplierDetailsFilledOut();
        }
    }
}