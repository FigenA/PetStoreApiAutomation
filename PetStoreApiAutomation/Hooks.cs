using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Allure.Net.Commons;
using PetStoreApiAutomation.API.Clients;
using TechTalk.SpecFlow;

namespace PetStoreApiAutomation
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly PetClient petClient = new PetClient();
        private readonly AllureLifecycle _allure;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _allure = AllureLifecycle.Instance;
        }

        [BeforeTestRun]
        public static void InitAllure()
        {
            AllureLifecycle.Instance.CleanupResultDirectory();
        }

        [AfterScenario("@pet")]
        public void CleanupPet()
        {
            if (_scenarioContext.ContainsKey("PetId"))
            {
                var petId = _scenarioContext.Get<long>("PetId");
                petClient.DeletePet(petId);
            }
        }
    }
}
