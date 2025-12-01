using PetStoreApiAutomation.API.Clients;
using PetStoreApiAutomation.API.Models.Pet;
using TechTalk.SpecFlow;

namespace PetStoreApiAutomation.StepDefinitions
{
    [Binding]
    public class PetTest
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly PetClient petClient = new PetClient();
        public PetTest(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"I have the pet id (\d+)")]
        public void IHavePetId(long id)
        {
            _scenarioContext["PetId"] = id;
        }

        [Given(@"I have the pet tag ""(.*)""")]
        public void IHavePetId(string tag)
        {
            _scenarioContext["PetTag"] = tag;
        }

        [Given(@"I have a pet:")]
        public void GivenIHaveAPet(Table table)
        {
            var row = table.Rows[0];
            var pet = new PetModel
            {
                Id = long.Parse(row["id"]),
                Name = row["name"],
                Status = row["status"],
                Category = new CategoryModel
                {
                    Id = long.Parse(row["categoryId"]),
                    Name = row["categoryName"]
                },
                PhotoUrls = row["photoUrls"]
                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                .Select(photo => photo.Trim()).ToArray(),

                Tags = row["tags"]
                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                .Select(tag =>
                {
                    var photoPart = tag.Split(":");
                    return new TagModel
                    {
                        Id = long.Parse(photoPart[0]),
                        Name = photoPart[1]
                    };
                }).ToArray()
            };
            _scenarioContext["PetId"] = pet.Id;
            if (pet.Tags != null && pet.Tags.Length > 0)
            {
                _scenarioContext["PetTag"] = pet.Tags[0].Name;
            }
            _scenarioContext["MyPet"] = pet;
            var response = petClient.AddPet(pet);
            _scenarioContext["ResponsePet"] = response;
        }

        [When(@"I create a new pet")]
        public void WhenICreateANewPet()
        {
            var payload = _scenarioContext["MyPet"] as PetModel;
            var response = petClient.AddPet(payload);
            _scenarioContext["ResponsePet"] = response;
        }

        [When(@"I call the pet service with Id")]
        public void WhenICallPetServiceWithId()
        {
            var petId = _scenarioContext.Get<long>("PetId");
            var response = petClient.GetPetById(petId);
            _scenarioContext["ResponsePet"] = response;
        }
        [Then(@"The response should contain my pet")]
        public void ThenTheResponseShouldContain()
        {
            PetModel expResponse = _scenarioContext["MyPet"] as PetModel;
            PetResponseModel actResponse = _scenarioContext["ResponsePet"] as PetResponseModel;
            Assert.That(expResponse.Id, Is.EqualTo(actResponse.Pet.Id));
            Assert.That(expResponse.Name, Is.EqualTo(actResponse.Pet.Name));
            Assert.That(expResponse.Status, Is.EqualTo(actResponse.Pet.Status));
        }

        [When(@"I update the pet with:")]
        public void WhenIUptadeThePet(Table table)
        {
            var row = table.Rows[0];
            PetModel pet = _scenarioContext["MyPet"] as PetModel;
            pet.Name = row["name"];
            pet.Status = row["status"];
            var response = petClient.UpdatePet(pet);
            _scenarioContext["MyPet"] = pet;
            _scenarioContext["ResponsePet"] = response;
        }

        [Given(@"I have the query parameter status with value ""(.*)""")]
        public void IHavePetQueryParameterStatus(string status)
        {
            _scenarioContext["Status"] = status;
        }

        [Given(@"I prepare an image file ""(.*)""")]
        public void GivenIPrepareImageFile(string fileName)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Test file not found: {path}");

            _scenarioContext["FilePath"] = path;
        }

        [Given(@"I prepare upload metadata ""(.*)""")]
        public void GivenIPrepareUploadMetadata(string metadata)
        {
            _scenarioContext["Metadata"] = metadata;
        }

        [Given(@"I prepare form parameters:")]
        public void GivenIPrepareFormParameters(Table table)
        {
            var formParams = new Dictionary<string, string>();
            foreach (var row in table.Rows)
            {
                formParams[row["key"]] = row["value"];
            }
            _scenarioContext["FormParams"] = formParams;
        }

        [When(@"I call the pet service with status")]
        public void WhenICallPetServiceWithStatus()
        {
            var status = _scenarioContext.Get<string>("Status");
            var response = petClient.GetPetByStatus(status);
            _scenarioContext["ResponsePets"] = response;
        }

        [When(@"I call the pet service with my tag")]
        public void WhenICallPetServiceWithTag()
        {
            var tag = _scenarioContext.Get<string>("PetTag");
            var response = petClient.GetPetByTag(tag);
            _scenarioContext["ResponsePets"] = response;
        }

        [Then(@"The response list should contain at least 1 pet")]
        public void ThenTheResponseListShouldContainPet()
        {
            List<PetModel> petResponseList = _scenarioContext.Get<List<PetModel>>("ResponsePets");
            var responseListSize = petResponseList.Count;
            Assert.That(responseListSize, Is.GreaterThan(0));
        }

        [Then(@"The response list should not contain anything")]
        public void ThenTheResponseListShouldNotContain()
        {
            List<PetModel> petResponseList = _scenarioContext.Get<List<PetModel>>("ResponsePets");
            var responseListSize = petResponseList.Count;
            Assert.That(responseListSize, Is.EqualTo(0));
        }

        [When(@"I send DELETE request")]
        public void WhenISendDeleteRequest()
        {
            var petId = _scenarioContext.Get<long>("PetId");
            var response = petClient.DeletePet(petId);
            _scenarioContext["ResponsePet"] = response;
        }

        [When(@"I upload the image")]
        public void WhenIUploadTheImage()
        {
            var petId = _scenarioContext.Get<long>("PetId");
            var filePath = _scenarioContext.Get<string>("FilePath");
            var parameter = _scenarioContext.Get<string>("Metadata");
            var response = petClient.ImageUpload(petId, filePath, parameter);
            _scenarioContext["ResponsePet"] = response;
        }

        [When(@"I update pet using form")]
        public void WhenIUpdatePetUsingForm()
        {
            var petId = _scenarioContext.Get<long>("PetId");
            var formParams = _scenarioContext.Get<Dictionary<string, string>>("FormParams");
            var response = petClient.UpdatePetWithForm(petId, formParams);
            _scenarioContext["ResponsePet"] = response;
        }

        [Then(@"The response code should be (.*)")]
        public void ThenResponseCodeShouldBe(int responseCode)
        {
            var petResponse = _scenarioContext["ResponsePet"] as PetResponseModel;
            Assert.That(responseCode, Is.EqualTo(petResponse.StatusCode));
        }

        [Then(@"The error message should contain ""(.*)""")]
        public void ThenResponseMessageShouldBe(string responseMessage)
        {
            var petResponse = _scenarioContext["ResponsePet"] as PetResponseModel;
            Assert.That(responseMessage, Is.EqualTo(petResponse.Message.Message));
        }

    }
}
