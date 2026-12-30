using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace LabCalculation.Views.Pages;

public partial class EGFRPage : UserControl
{
    public EGFRPage()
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

        // Resolve serum creatinine in mg/dL.
        double scr = 0;
        bool hasMg = double.TryParse(
            CreatinineMgInput.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out scr);

        bool ageValid = double.TryParse(
            AgeInput.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double age);

        if (!ageValid)
        {
            ShowError("Please enter a valid age.");
            return;
        }

        if (scr <= 0 || age <= 0 || age > 120)
        {
            ShowError("Please enter valid positive values (age ≤ 120).");
            return;
        }

        bool isFemale = SexInput.SelectedIndex == 1;

        // CKD-EPI 2021 (race-free)
        double kappa = isFemale ? 0.7 : 0.9;
        double alpha = isFemale ? -0.241 : -0.302;
        double femaleFactor = isFemale ? 1.012 : 1.0;

        double ratio = scr / kappa;

        double egfr =
            142
            * Math.Pow(Math.Min(ratio, 1.0), alpha)
            * Math.Pow(Math.Max(ratio, 1.0), -1.200)
            * Math.Pow(0.9938, age)
            * femaleFactor;

        EGFRResultText.Text = $"{egfr:F0}";

        // KDIGO GFR categories
        string category;
        string interpretation;

        if (egfr >= 90)
        {
            category = "G1 — Normal or high (≥ 90)";
            interpretation = "Normal kidney function; presence of kidney damage requires other markers.";
        }
        else if (egfr >= 60)
        {
            category = "G2 — Mildly decreased (60–89)";
            interpretation = "Mildly decreased GFR; interpret alongside albuminuria and clinical context.";
        }
        else if (egfr >= 45)
        {
            category = "G3a — Mildly to moderately decreased (45–59)";
            interpretation = "Moderately decreased kidney function.";
        }
        else if (egfr >= 30)
        {
            category = "G3b — Moderately to severely decreased (30–44)";
            interpretation = "Severely decreased kidney function.";
        }
        else if (egfr >= 15)
        {
            category = "G4 — Severely decreased (15–29)";
            interpretation = "Severely decreased kidney function; nephrology referral recommended.";
        }
        else
        {
            category = "G5 — Kidney failure (< 15)";
            interpretation = "Kidney failure; renal replacement therapy may be needed.";
        }

        CategoryText.Text = $"GFR Category: {category}";
        InterpretationText.Text = $"Interpretation: {interpretation}";
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        CreatinineMgInput.Text = ""; 
        AgeInput.Text = "";
        SexInput.SelectedIndex = 0;

        EGFRResultText.Text = "--";
        CategoryText.Text = "GFR Category: --";
        InterpretationText.Text = "Interpretation: --";
        HideError();
    }
}