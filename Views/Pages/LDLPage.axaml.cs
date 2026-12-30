
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Globalization;

namespace LabCalculation.Views.Pages;

public partial class LDLPage : UserControl
{
    public LDLPage()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";

        bool cholesterolValid = double.TryParse(
            CholesterolInput.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double cholesterol);

        bool triglyceridesValid = double.TryParse(
            TriglyceridesInput.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double triglycerides);

        bool hdlValid = double.TryParse(
            HDLInput.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double hdl);

        if (!cholesterolValid ||
            !triglyceridesValid ||
            !hdlValid)
        {
            ErrorText.Text = "Please enter valid numeric values.";
            return;
        }

        if (cholesterol <= 0 || triglycerides < 0 || hdl <= 0)
        {
            ErrorText.Text = "Please enter valid positive values.";
            return;
        }

        if (triglycerides >= 400)
        {
            ErrorText.Text =
                "Friedewald calculation is unreliable when TG is 400 mg/dL or higher.";
            return;
        }

        if (hdl >= cholesterol)
        {
            ErrorText.Text =
                "HDL must be less than total cholesterol.";
            return;
        }

        double ldl = cholesterol - (triglycerides / 5 + hdl);

        if (ldl < 0)
        {
            ErrorText.Text =
                "Calculated LDL is negative. Please verify the input values.";
            return;
        }

        ResultText.Text = $"{ldl:F2} mg/dL";
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        CholesterolInput.Text = "";
        TriglyceridesInput.Text = "";
        HDLInput.Text = "";

        ResultText.Text = "-- mg/dL";
        ErrorText.Text = "";
    }
}
