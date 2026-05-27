using System.Windows;
using OpcUaJsonServer.ViewModels;

namespace OpcUaJsonServer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainViewModel();
    }
}