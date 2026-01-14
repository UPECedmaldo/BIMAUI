namespace BIMAUI;

public partial class UserPage : ContentPage
{
	public UserPage()
	{
		InitializeComponent();
	}
    private async void Button_Clicked(object sender, EventArgs e)
    {
        Uri uri = new Uri("https://cyber.gouv.fr/sites/default/files/2017/06/guide-charte-utilisation-moyens-informatiques-outils-numeriques_anssi.pdf");

        await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);

    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage());
    }
}