using System.Net.Http;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;
using System;

namespace BIMAUI
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        // Méthode de hachage MD5
        public static string GetMd5Hash(MD5 md5Hash, string input)
        {
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }

        // Méthode déclenchée lors du clic sur le bouton "Se connecter"
        private async void Button_Clicked(object sender, EventArgs e)
        {
            // Récupération des informations de l'utilisateur depuis les champs Entry
            string pseudoText = pseudo.Text;
            string passText = pass.Text;

            // Hachage du mot de passe
            string hash;
            using (MD5 md5Hash = MD5.Create())
            {
                hash = GetMd5Hash(md5Hash, passText);
            }

            // Création du client HTTP
            HttpClient client = new HttpClient();
            var restURL = $"http://10.0.2.2:5013/Login?pseudo={pseudoText}&pass={hash}";
            client.BaseAddress = new Uri(restURL);

            try
            {
                // Appel à l'API de connexion
                HttpResponseMessage response = await client.GetAsync(restURL);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    if (Convert.ToBoolean(content))
                    {
                        // Connexion réussie, navigation vers la page principale
                        await DisplayAlert("Alerte", "Connexion utilisateur réussie", "OK");
                        await Navigation.PushAsync(new MainPage());
                    }
                    else
                    {
                        // Connexion échouée
                        await DisplayAlert("Alerte", "Connexion utilisateur refusée", "Annuler");
                    }
                }
                else
                {
                    // Erreur de connexion à l'API
                    await DisplayAlert("Alerte", "Pas de connexion avec l'API", "Annuler");
                }
            }
            catch (Exception ex)
            {
                // Gestion des erreurs éventuelles
                await DisplayAlert("Erreur", "Une erreur s'est produite : " + ex.Message, "OK");
            }
        }

        // Méthode pour le bouton "Réinitialisez votre mot de passe" (à personnaliser si nécessaire)
        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            await DisplayAlert("Réinitialisation", "Fonctionnalité à implémenter", "OK");
        }
    }
}
