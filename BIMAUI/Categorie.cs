using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BIMAUI
{
    public class Categorie
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("titre")]
        public string Titre { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        public Categorie(int id, string titre, int count, string description, string image)
        {
            Id = id;
            Titre = titre;
            Count = count;
            Description = description;
            Image = image;
        }
    }
}
