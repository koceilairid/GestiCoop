using System.Windows;

namespace GestiCoop.UI.Views;

public partial class RapportsView : Window
{
    public RapportsView()
    {
        InitializeComponent();
        DataContext = new RapportsViewModel();
    }
}
