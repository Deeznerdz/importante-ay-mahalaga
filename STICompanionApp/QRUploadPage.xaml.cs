namespace STICompanionApp
{

    public partial class QRUploadPage : ContentPage
    {
        public QRUploadPage()
        {
            InitializeComponent();
        }

        private async void OnScanClicked(object sender, EventArgs e)
        {
            await DisplayAlert("QR Scanner",
                "Scanning QR Code for attendance...",
                "OK");
        }

        private async void OnUploadClicked(object sender, EventArgs e)
        {
            var result = await FilePicker.Default.PickAsync();

            if (result != null)
            {
                await DisplayAlert("Upload Successful",
                    $"File Selected: {result.FileName}",
                    "OK");
            }
        }
    }
}