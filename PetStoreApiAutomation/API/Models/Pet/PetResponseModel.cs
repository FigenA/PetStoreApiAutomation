using System.Net;

namespace PetStoreApiAutomation.API.Models.Pet;

    public class PetResponseModel
    {
          public int StatusCode {get; set; } 

          public PetModel Pet { get; set;}

          public MessageModel Message { get; set;}
    }
