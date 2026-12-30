// using Avalonia.Controls;

// namespace LabCalculation.Views.Pages;

// public partial class AGRatioPage : UserControl
// {
//     public AGRatioPage()
//     {
//         InitializeComponent();
//     }
// }


using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Globalization;

namespace LabCalculation.Views.Pages;

public partial class AGRatioPage : UserControl
{
    public AGRatioPage()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";

        bool totalValid = double.TryParse(
            TotalProteinInput.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double totalProtein);

        bool albuminValid = double.TryParse(
            AlbuminInput.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double albumin);

        if (!totalValid || !albuminValid)
        {
            ErrorText.Text = "Please enter valid numeric values.";
            return;
        }

        if (totalProtein <= 0 || albumin <= 0)
        {
            ErrorText.Text = "Values must be greater than zero.";
            return;
        }

        if (albumin >= totalProtein)
        {
            ErrorText.Text = "Albumin must be less than total protein.";
            return;
        }

        double globulin = totalProtein - albumin;
        double ratio = albumin / globulin;

        ResultText.Text = $"{ratio:F2} : 1";
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        TotalProteinInput.Text = "";
        AlbuminInput.Text = "";
        ResultText.Text = "-- : 1";
        ErrorText.Text = "";
    }
}
