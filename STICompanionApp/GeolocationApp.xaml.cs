namespace STICompanionApp;

public partial class GeolocationPage : ContentPage
{
    public GeolocationPage()
    {
        InitializeComponent();
    }

    private async void OnLocationClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Location",
            "Fetching current GPS location...",
            "OK");
    }
}