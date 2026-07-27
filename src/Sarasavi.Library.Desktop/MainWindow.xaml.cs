using System.Windows;
using Sarasavi.Library.Desktop.ViewModels;

namespace Sarasavi.Library.Desktop;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
