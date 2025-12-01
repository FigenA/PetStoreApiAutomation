using System;

namespace PetStoreApiAutomation.API.Models.Pet;

public class MessageModel
{
    public int Code { get; set; }

    public string Type { get; set; }

    public string Message { get; set; }
}
