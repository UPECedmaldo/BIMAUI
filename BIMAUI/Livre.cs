using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BIMAUI
{
    public class Livre
    {
        [JsonProperty("titre")]
        public string Titre { get; set; }

        [JsonProperty("auteur")]
        public string Auteur { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("prix")]
        public double Prix { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        public Livre(string titre, string auteur, string description, double prix, string icon)
        {
            Titre = titre;
            Auteur = auteur;
            Description = description;
            Prix = prix;
            Icon = icon;
        }
    }
}
