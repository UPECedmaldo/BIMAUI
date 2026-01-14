using Microsoft.AspNetCore.Mvc;

namespace APIBIBLE.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategorieController : ControllerBase
    {
        private readonly ILogger<CategorieController> _logger;

        public CategorieController(ILogger<CategorieController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetCategories")]
        public IEnumerable<Categorie> Get()
        {
            var categories = new List<Categorie>
            {
                new Categorie(1, "Jeux Vidéo", 200, "Tout sur les jeux vidéo et l'industrie du gaming", "dotnet_bot.png"),
                new Categorie(2, "Cinéma", 150, "Films cultes, nouveautés et critiques cinéma", "dotnet_bot.png"),
                new Categorie(3, "Séries TV", 120, "Les meilleures séries du moment et classiques", "dotnet_bot.png"),
                new Categorie(4, "Musique", 180, "Genres, artistes et histoire de la musique", "dotnet_bot.png"),
                new Categorie(5, "Livres", 140, "Romans, BD, mangas et essais littéraires", "dotnet_bot.png"),
                new Categorie(6, "Sport", 170, "Football, basketball, tennis et autres sports", "dotnet_bot.png"),
                new Categorie(7, "Cuisine", 90, "Recettes, techniques et actualité culinaire", "dotnet_bot.png"),
                new Categorie(8, "Voyage", 110, "Destinations, conseils et expériences de voyage", "dotnet_bot.png"),
                new Categorie(9, "Technologie", 130, "Innovations, gadgets et tendances high-tech", "dotnet_bot.png"),
                new Categorie(10, "Science-fiction & Fantastique", 100, "Œuvres majeures de la SF et du fantastique", "dotnet_bot.png")
            };

            return categories;
        }
    }

    public class Categorie
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public int Count { get; set; }
        public string Description { get; set; }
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
