using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Globalization;

namespace LabCalculation.Views.Pages;

public partial class uACRPage : UserControl
{
    public uACRPage()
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
        CategoryPanel.IsVisible = false;

        bool albuminValid = double.TryParse(
            AlbuminInput.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double albumin);

        bool creatinineValid = double.TryParse(
            CreatinineInput.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double creatinine);

        if (!albuminValid || !creatinineValid)
        {
            ShowError("Please enter valid numeric values.");
            return;
        }

        if (albumin <= 0 || creatinine <= 0)
        {
            ShowError("Please enter valid positive values.");
            return;
        }

        double uacr = albumin / creatinine;

        ResultText.Text = $"{uacr:F2}";

        // KDIGO categories
        string category;
        if (uacr < 30)
            category = "A1 — Normal to mildly increased (< 30)";
        else if (uacr < 300)
            category = "A2 — Moderately increased (30–300)";
        else
            category = "A3 — Severely increased (> 300)";

        CategoryText.Text = category;
        CategoryPanel.IsVisible = true;
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        AlbuminInput.Text = "";
        CreatinineInput.Text = "";

        ResultText.Text = "--";
        CategoryText.Text = "";
        CategoryPanel.IsVisible = false;
        HideError();
    }
}