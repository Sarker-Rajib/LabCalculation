using Avalonia.Controls;
using Avalonia.Interactivity;
using LabCalculation.Views.Pages; 
namespace LabCalculation;
using LabCalculation.Services;
using System;
using System.Threading.Tasks;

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


    public async void CheckForUpdates_Click(
        object? sender,
        RoutedEventArgs e)
    {
        try
        {
            var updateService = new UpdateService();

            var update = await updateService.CheckForUpdateAsync();

            if (update == null)
            {
                await ShowUpdateDialog(
                    "No Updates",
                    "You are using the latest version.");
                return;
            }

            await ShowUpdateDialog(
                $"Update Available: v{update.Version}",
                $"A new version is available!\n\n" +
                $"Release notes:\n{update.ReleaseNotes}\n\n" +
                "The installer is available on GitHub Releases.");
        }
        catch (Exception ex)
        {
            await ShowUpdateDialog(
                "Update Check Failed",
                ex.Message);
        }
    }

    private async Task ShowUpdateDialog(
        string title,
        string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 420,
            Height = 260,
            WindowStartupLocation =
                WindowStartupLocation.CenterOwner,

            Content = new TextBlock
            {
                Text = message,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Margin = new Avalonia.Thickness(20)
            }
        };

        await dialog.ShowDialog(this);
    }

    
}

