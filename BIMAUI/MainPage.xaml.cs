using System.Globalization;
using System.Text;
using Newtonsoft.Json;

namespace BIMAUI
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            //LoadDataFromAPI();
            loadDataFromLocalAssets();
        }

        /*public async void LoadDataFromAPI()
        {
            try
            {
                HttpClient client = new HttpClient();
                var restURL = "http://10.0.2.2:5013/Categorie";
                client.BaseAddress = new Uri(restURL);

                HttpResponseMessage response = await client.GetAsync(restURL);
                var content = await response.Content.ReadAsStringAsync();
                var items = JsonConvert.DeserializeObject<List<Categorie>>(content);
                lv.ItemsSource = items;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }*/
        public async void loadDataFromLocalAssets()
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("Categorie.json");
                using var reader = new StreamReader(stream);
                var content = await reader.ReadToEndAsync();

                var items = JsonConvert.DeserializeObject<List<Categorie>>(content);

                Console.WriteLine($"Nombre de catégories chargées : {items?.Count}");

                lv.ItemsSource = items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement des catégories : {ex.Message}");
            }
        }


        private async void lv_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Categorie selectedCategory)
            {
                // Nettoyer les accents du titre de la catégorie
                string jsonFileName = RemoveAccents(selectedCategory.Titre.Replace(" ", ""));

                // Vérifier que le fichier existe dans les ressources
                try
                {
                    // Tenter de charger le fichier JSON correspondant
                    using var stream = await FileSystem.OpenAppPackageFileAsync(jsonFileName + ".json");
                    using var reader = new StreamReader(stream);
                    var content = await reader.ReadToEndAsync();

                    // Désérialiser le contenu du fichier JSON en une liste d'objets Livre (ou d'autres objets selon ton modèle)
                    var items = JsonConvert.DeserializeObject<List<Livre>>(content);

                    Console.WriteLine($"Nombre d'éléments chargés : {items?.Count}");

                    // Passer les données vers la nouvelle page
                    await Navigation.PushAsync(new LivrePage(items));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors du chargement du fichier {jsonFileName}: {ex.Message}");
                }
            }
        }


        // Fonction pour enlever les accents
        private string RemoveAccents(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }



        private async void ToolbarItem_Clicked(object sender, EventArgs e)
        {
            //Console.WriteLine("On va faire ça apres");
            await Navigation.PushAsync(new UserPage());
        }
    }

}
