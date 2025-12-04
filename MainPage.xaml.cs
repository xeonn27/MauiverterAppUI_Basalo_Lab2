namespace MauiverterAppUI_Basalo_Lab2
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnMenuTapped(object sender, TappedEventArgs e)
        {
            // 1. Get the parameter we sent from XAML (e.g., "Information")
            string category = (string)e.Parameter;

            // 2. Check which button was pressed and navigate
            if (category == "Information")
            {
                // Navigate to the InformationPage we created earlier
                await Navigation.PushAsync(new InformationPage());
            }
            else
            {
                // Placeholder for buttons you haven't built yet
                await DisplayAlert("Coming Soon", $"{category} converter is under construction!", "OK");
            }
        }
    }
}
