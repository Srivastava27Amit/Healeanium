using AgressoUITest.Modules;
using AgressoUITest.UserMessages;
using System;
using TechTalk.SpecFlow;
using WebUIFramework.Utils;

namespace AgressoUITest.Steps
{
    // [Parallelizable]
    [Binding]
    public class PurchaseOrderSteps : BaseStep
    {
        private readonly Module _module;

        public PurchaseOrderSteps(ScenarioContext scenarioContext, Module module) : base(scenarioContext)
        {
            _module = module;
        }

        [When(@"I generate a good receipt against the purchase order")]
        public void WhenIGenerateAGoodReceiptAgainstThePurchaseOrder()
        {
            _module.Common.CloseWindow();
            _module.PurchaseOrder.GenerateReciept(ScenarioContext["PurchaseOrder"].ToString(), ScenarioContext["Price"].ToString());
        }

        [Then(@"the good receipt should be generated successfully\.")]
        public void ThenTheGoodReceiptShouldBeGeneratedSuccessfully_()
        {
            _module.Common.ValidateSuccessBody(Messages.goodRecieptIsSuccessfullyCreated, true);
        }

        [When(@"I enter \(Previously Received Amount \+ Amount Received\) > Ordered Amount\.")]
        public void WhenIEnterPreviouslyReceivedAmountAmountReceivedOrderedAmount_()
        {
            ScenarioContext["AmountRecieved"] = RandomUtils.RandomizeNumericString(2);
            _module.PurchaseOrder.EnterAmount(ScenarioContext["PurchaseOrder"].ToString(), ScenarioContext["AmountRecieved"].ToString());
        }

        [Then(@"Error message popup with details that changes are not saved\.""")]
        public void ThenErrorMessagePopupWithDetailsThatChangesAreNotSaved_()
        {
            _module.Common.ValidateErrorMessageInPopUp(Messages.errorMessageChangesNotSaved);
            _module.Common.ValidateErrorMessage(_module.PurchaseOrder._pageFactory.GoodRecievedPage.errorMessage.Replace("**AmountRecieved**", ScenarioContext["AmountRecieved"].ToString()));
        }

        [When(@"I generate a good receipt against the purchase order with less amount")]
        public void WhenIGenerateAGoodReceiptAgainstThePurchaseOrderWithLessAmount()
        {
            _module.Common.CloseWindow();
            var randomNumber = RandomUtils.RandomNumeric(20);
            ScenarioContext["GoodReturnPrice"] = randomNumber;
            _module.PurchaseOrder.GenerateReciept(ScenarioContext["PurchaseOrder"].ToString(), (Convert.ToDecimal(ScenarioContext["Price"].ToString()) - randomNumber).ToString());
        }

        [When(@"I generate a reciept against the purchase order by good return option")]
        public void WhenIGenerateARecieptAgainstThePurchaseOrderByGoodReturnOption()
        {
            _module.Common.CloseWindow();
            _module.PurchaseOrder.GenerateReciept(ScenarioContext["PurchaseOrder"].ToString(), ScenarioContext["GoodReturnPrice"].ToString(), false);
        }

        [Then(@"the good return receipt should be generated successfully\.")]
        public void ThenTheGoodReturnReceiptShouldBeGeneratedSuccessfully_()
        {
            ThenTheGoodReceiptShouldBeGeneratedSuccessfully_();
        }
    }
}