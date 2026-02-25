using TechTalk.SpecFlow;
using AgressoUITest.Modules;
using AgressoUITest.TestData.EA;
using NUnit.Framework;

namespace AgressoUITest.Steps
{
    [Binding]
    public class SupplierSteps : BaseStep
    {
        private readonly Module _module;
        private readonly SupplierData _supplierData;

        public SupplierSteps(ScenarioContext scenarioContext, Module module, SupplierData supplierData) : base(scenarioContext)
        {
            _module = module;
            _supplierData = supplierData;
        }

        [When(@"the User navigates to Procurement->Supplier Information->Suppliers")]
        public void WhenTheUserNavigatesToProcurement_SupplierInformation_Suppliers()
        {
            _module.Suppliers.OpenSuppliers();
        }

        [When(@"the User searches for a supplier")]
        public void WhenTheUserSearchesForSupplier()
        {
            bool areSupplierDetailsDisplayed = _module.Suppliers.SearchForSupplier(_supplierData);
            ScenarioContext.Set(areSupplierDetailsDisplayed, "areSupplierDetailsDisplayed");
        }

        [Then(@"verify User should be able to see supplier details")]
        public void ThenSupplierDetailsShouldBeDisplayed()
        {
            _module.Suppliers.CheckIfSupplierDetailsAreFilled();
            bool areSupplierDetailsDisplayed = (bool)ScenarioContext["areSupplierDetailsDisplayed"];
            Assert.IsTrue(areSupplierDetailsDisplayed, "Supplier details are not displayed");
        }
    }
}