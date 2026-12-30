using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using LabCalculation.Views.Pages;

namespace LabCalculation.Views.Pages;

public partial class HomePage : UserControl
{
    public HomePage()
    {
        InitializeComponent();
    }

    private MainWindow? GetMainWindow()
        => TopLevel.GetTopLevel(this) as MainWindow;

    private void LDL_Click(object? sender, PointerPressedEventArgs e)
        => GetMainWindow()?.LDL_Click(null, new RoutedEventArgs());

    private void TIBC_Click(object? sender, PointerPressedEventArgs e)
        => GetMainWindow()?.TIBC_Click(null, new RoutedEventArgs());

    private void AGRatio_Click(object? sender, PointerPressedEventArgs e)
        => GetMainWindow()?.AGRatio_Click(null, new RoutedEventArgs());
}