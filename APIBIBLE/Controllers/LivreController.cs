using Microsoft.AspNetCore.Mvc;

namespace APIBIBLE.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LivreController : ControllerBase
    {
        private readonly ILogger<LivreController>_logger;

        public LivreController(ILogger<LivreController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetLivres")]
        public IEnumerable<Livre> Get()
        {
            Livre[] livres =
            {
                new Livre("Titre1", "auteur1", "Lorem Ipsum....", 10, "icon_livre_roman.jpg"),
                new Livre("Titre2", "auteur2", "Lorem Ipsum....", 15, "icon_livre_roman.jpg"),
                new Livre("Titre3", "auteur3", "Lorem Ipsum....", 20, "icon_livre_roman.jpg"),
                new Livre("Titre4", "auteur4", "Lorem Ipsum....", 25, "icon_livre_roman.jpg")
            };

            return livres;
        }
    }

    // Classe Livre, à définir selon tes besoins
    public class Livre
    {
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public string Description { get; set; }
        public double Prix { get; set; }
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
