using TechTalk.SpecFlow;

namespace AgressoUITest.Steps
{
    public abstract class BaseStep
    {
        protected internal BaseStep(ScenarioContext scenarioContext)
        {
            this.ScenarioContext = scenarioContext;
        }

        protected internal BaseStep(ScenarioContext scenarioContext, FeatureContext featureContext)
        {
            this.ScenarioContext = scenarioContext;
            this.FeatureContext = featureContext;
        }

        /// <summary>
        /// Context injection using Scenario context object
        /// </summary>
        internal ScenarioContext ScenarioContext { get; set; }

        internal FeatureContext FeatureContext { get; set; }
    }
}