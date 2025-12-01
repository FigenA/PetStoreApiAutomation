using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetStoreApiAutomation.API.Models.Pet
{
    public class PetModel
    {
        public long Id { get; set; }

        public CategoryModel Category { get; set; }

        public string Name { get; set; }

        public string[] PhotoUrls { get; set; }

        public TagModel[] Tags { get; set; }

        public string Status { get; set; }
    }
}
