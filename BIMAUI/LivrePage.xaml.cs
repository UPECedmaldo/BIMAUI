using Microsoft.Maui.Controls;
using BIMAUI;
using Newtonsoft.Json;

namespace BIMAUI
{
    public partial class LivrePage : ContentPage
    {

        private List<Livre> livres;
        public LivrePage(List<Livre> livres)
        {
            InitializeComponent();
            this.livres = livres;
            lv.ItemsSource = livres;  // Affiche les livres dans une ListView
        }
    }
}