namespace MauiverterAppUI_Basalo_Lab2;

public partial class InformationPage : ContentPage
{
    public InformationPage()
    {
        InitializeComponent();

        // Optional: Set default selection so the app doesn't crash on load
        FromPicker.SelectedIndex = 0; // Bit
        ToPicker.SelectedIndex = 1;   // Byte
    }

    // This method runs every time the text changes or a picker changes
    private void OnConversionChanged(object sender, EventArgs e)
    {
        // 1. Validation: If the entry is empty or pickers aren't selected, do nothing
        if (string.IsNullOrEmpty(InputEntry.Text) ||
            FromPicker.SelectedIndex == -1 ||
            ToPicker.SelectedIndex == -1)
        {
            ResultLabel.Text = "0";
            return;
        }

        // 2. Try to parse the number. If user types "abc", this prevents a crash.
        if (double.TryParse(InputEntry.Text, out double value))
        {
            string fromUnit = FromPicker.SelectedItem.ToString();
            string toUnit = ToPicker.SelectedItem.ToString();

            // 3. Perform the conversion
            double result = ConvertValues(value, fromUnit, toUnit);

            // 4. Update the result label
            ResultLabel.Text = result.ToString("0.####"); // Displays up to 4 decimal places
        }
        else
        {
            // If input is invalid
            ResultLabel.Text = "0";
        }
    }

    // Helper method inside the same class to keep things tidy
    private double ConvertValues(double value, string fromUnit, string toUnit)
    {
        // Step A: Convert everything to "Bits" first (Base Unit)
        double valueInBits = 0;

        switch (fromUnit)
        {
            case "Bit": valueInBits = value; break;
            case "Byte": valueInBits = value * 8; break;
            case "Kilobyte": valueInBits = value * 8 * 1024; break;
            case "Megabyte": valueInBits = value * 8 * 1024 * 1024; break;
            case "Gigabyte": valueInBits = value * 8 * 1024 * 1024 * 1024; break;
        }

        // Step B: Convert "Bits" to the Target Unit
        double finalResult = 0;

        switch (toUnit)
        {
            case "Bit": finalResult = valueInBits; break;
            case "Byte": finalResult = valueInBits / 8; break;
            case "Kilobyte": finalResult = valueInBits / (8 * 1024); break;
            case "Megabyte": finalResult = valueInBits / (8 * 1024 * 1024); break;
            case "Gigabyte": finalResult = valueInBits / (8.0 * 1024 * 1024 * 1024); break;
        }

        return finalResult;
    }
}