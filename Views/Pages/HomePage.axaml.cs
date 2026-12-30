using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity; 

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

    private void uACR_Click(object? sender, PointerPressedEventArgs e)
        => GetMainWindow()?.ACR_Click(null, new RoutedEventArgs());

    private void EGFR_Click(object? sender, PointerPressedEventArgs e)
        => GetMainWindow()?.GFR_Click(null, new RoutedEventArgs());


}