using Avalonia.Controls;
using Avalonia.Interactivity;
using LabCalculation.Views.Pages;

namespace LabCalculation;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        NavigateTo(new HomePage());
    }

    public void NavigateTo(Control page)
    {
        PageContent.Content = page;
    }

    public void Home_Click(object? sender, RoutedEventArgs e)
    {
        NavigateTo(new HomePage());
    }

    public void LDL_Click(object? sender, RoutedEventArgs e)
    {
        NavigateTo(new LDLPage());
    }

    public void TIBC_Click(object? sender, RoutedEventArgs e)
    {
        NavigateTo(new TIBCPage());
    }

    public void AGRatio_Click(object? sender, RoutedEventArgs e)
    {
        NavigateTo(new AGRatioPage());
    }

    public void ACR_Click(object? sender, RoutedEventArgs e)
    {
        NavigateTo(new uACRPage());
    }

    public void GFR_Click(object? sender, RoutedEventArgs e)
    {
        NavigateTo(new EGFRPage());
    }
}