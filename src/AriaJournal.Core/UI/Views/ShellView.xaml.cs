// =============================================================================
// فایل: src/AriaJournal.Core/UI/Views/ShellView.xaml.cs
// =============================================================================

using System;
using System.Windows;
using AriaJournal.Core.UI.ViewModels;

namespace AriaJournal.Core.UI.Views;

public partial class ShellView : Window
{
    public ShellView()
    {
        InitializeComponent();
        Closed += OnWindowClosed;
        Loaded += OnWindowLoaded;
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DataContext is ShellViewModel vm)
            {
                await vm.InitializeAsync();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"خطا در بارگذاری صفحه اصلی:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                "خطا",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        if (DataContext is ShellViewModel vm)
        {
            vm.Cleanup();
        }
    }
}