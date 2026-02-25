using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.Modules;
using AgressoUITest.Pages;
using TechTalk.SpecFlow;
using WebUIFramework.Utils;

namespace AgressoUITest.Steps
{
    [Binding]
    internal class CommonSteps : BaseStep
    {
        private readonly Module _module;
        private readonly PageFactory _pageFactory;

        public CommonSteps(ScenarioContext scenarioContext, Module module, PageFactory pageFactory) : base(scenarioContext)
        {
            _pageFactory = pageFactory;
            _module = module;
        }

        [Given(@"User logged into the application")]
        public void GivenUserLoggedIntoTheApplication()
        {
            _pageFactory.CommonPage.Login(ConfigManager.GetConfiguration("applicationUserName"));
            ScenarioContext["ClientType"] = ApplicationConfiguration.Client;
        }

        [Given(@"User logged into the application with client '([^']*)'")]
        public void GivenUserLoggedIntoTheApplicationWithClient(string clientType)
        {
            ScenarioContext["ClientType"] = clientType;
            ApplicationConfiguration.Client = clientType;
            _pageFactory.CommonPage.Login(ConfigManager.GetConfiguration("applicationUserName"), client: clientType);
        }

        [When(@"ClickElement on Submit")]
        public void WhenClickOnSubmit()
        {
            _pageFactory.CommonPage.Submit();
        }

        [When(@"I ClickElement on save As draft")]
        public void WhenIClickOnSaveAsDraft()
        {
            _pageFactory.CommonPage.SaveAsDraft();
            ScenarioContext["TransactionNumber"] = _pageFactory.CommonPage.GetTaskNumber();
            _pageFactory.CommonPage.OK();
        }

        [When(@"User clicks on client name dropdown from home page")]
        public void WhenUserClicksOnClientNameDropdownFromHomePage()
        {
            _module.Common.SwitchClient(Enum.ClientType.EH);
        }

        [Then(@"User should be able to switch between different clients")]
        public void ThenUserShouldBeAbleToSwitchBetweenDifferentClients()
        {
            _module.Common.ValidateClientIsChanged(Enum.ClientType.EH);
            _module.Common.SwitchClient(Enum.ClientType.ET);
            _module.Common.ValidateClientIsChanged(Enum.ClientType.ET);
        }

        [Then(@"workflow should be rejected successfully")]
        public void ThenWorkflowShouldBeRejectedSuccessfully()
        {
            _pageFactory.WorkFlowCommonPage.ValidateTextInWorkFlow(WorkFlowStatus.Rejected.ToString());
            _module.Common.CloseWindow();
        }

        [When(@"user upload the scanned document")]
        public void WhenUserUploadTheScannedDocument()
        {
            _module.Common.AddDocument();
        }
    }
}