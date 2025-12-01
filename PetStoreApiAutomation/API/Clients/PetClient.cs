using Newtonsoft.Json;
using PetStoreApiAutomation.API.Models.Pet;
using PetStoreApiAutomation.Core.Base;
using RestSharp;
using System.Net;

namespace PetStoreApiAutomation.API.Clients
{
    public class PetClient : ApiBaseClient
    {
        public PetResponseModel GetPetById(long id)
        {
            var restResponse = Get($"/pet/{id}");
            return GeneratePetResponseModel(restResponse);
        }
        public PetResponseModel AddPet(PetModel petModel)
        {
            var restResponse = Post("/pet", petModel);
            return GeneratePetResponseModel(restResponse);
        }
        public PetResponseModel UpdatePet(PetModel petModel)
        {
            var restResponse = Put("/pet", petModel);
            return GeneratePetResponseModel(restResponse);
        }
        public List<PetModel> GetPetByStatus(string status)
        {
            var restResponse = Get($"/pet/findByStatus?status={status}");
            Assert.That((int)restResponse.StatusCode, Is.EqualTo(200));
            return Deserialize<List<PetModel>>(restResponse);
        }
        public List<PetModel> GetPetByTag(string tag)
        {
            var restResponse = Get($"/pet/findByTags?tags={tag}");
            Assert.That((int)restResponse.StatusCode, Is.EqualTo(200));
            return Deserialize<List<PetModel>>(restResponse);
        }
        public PetResponseModel DeletePet(long id)
        {
            var restResponse = Delete($"/pet/{id}");
            return GeneratePetResponseModel(restResponse);
        }
        public PetResponseModel ImageUpload(long id, string filePath, string? additionalMetadata = null)
        {
            Dictionary<string, string> parameters = null;
            if (additionalMetadata != null)
            {
                parameters = new Dictionary<string, string>
                {
                    { "additionalMetadata", additionalMetadata }
                };
            }

            var restResponse = UploadFile($"/pet/{id}/uploadImage", filePath, parameters);
            return GeneratePetResponseModel(restResponse);
        }
        public PetResponseModel UpdatePetWithForm(long id, Dictionary<string, string> formParams)
        {
            var restResponse = PostForm($"/pet/{id}", formParams);
            return GeneratePetResponseModel(restResponse);
        }
        private PetResponseModel GeneratePetResponseModel(RestResponse restResponse)
        {
            var petResponse = new PetResponseModel { StatusCode = (int)restResponse.StatusCode };
            if (restResponse.StatusCode == HttpStatusCode.OK)
            {
                petResponse.Pet = Deserialize<PetModel>(restResponse);
            }
            else
            {
                petResponse.Message = Deserialize<MessageModel>(restResponse);
            }
            return petResponse;
        }
    }
}
