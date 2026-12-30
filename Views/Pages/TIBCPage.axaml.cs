using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Globalization;

namespace LabCalculation.Views.Pages;

public partial class TIBCPage : UserControl
{
    public TIBCPage()
    {
        InitializeComponent();
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorPanel.IsVisible = true;
    }

    private void HideError()
    {
        ErrorText.Text = "";
        ErrorPanel.IsVisible = false;
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        HideError();

        bool ironValid = double.TryParse(
            IronInput.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double iron);

        bool tibcValid = double.TryParse(
            TIBCInput.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double tibc);

        if (!ironValid || !tibcValid)
        {
            ShowError("Please enter valid numeric values.");
            return;
        }

        if (iron <= 0 || tibc <= 0)
        {
            ShowError("Please enter valid positive values.");
            return;
        }

        if (iron > tibc)
        {
            ShowError("Serum iron cannot exceed TIBC.");
            return;
        }

        // Adjust this formula if your actual TIBC logic differs.
        double result = iron + tibc;

        ResultText.Text = $"{result:F2} µg/dL";
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        IronInput.Text = "";
        TIBCInput.Text = "";

        ResultText.Text = "-- µg/dL";
        HideError();
    }
}