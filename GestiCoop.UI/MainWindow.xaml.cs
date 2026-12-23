using System.Windows;
using System.Windows.Controls;

namespace GestiCoop.UI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new OffreListeViewModel();
    }

    // clic dans le menu de gauche
    private void Menu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => Navigation.ChoisirMenu(this, (ListBox)sender);
}
