using System.Windows;
using System.Windows.Controls;

namespace GestiCoop.UI.Views;

public partial class EntreprisesView : Window
{
    public EntreprisesView()
    {
        InitializeComponent();
        DataContext = new EntreprisesViewModel();
    }

    // clic dans le menu de gauche
    private void Menu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => Navigation.ChoisirMenu(this, (ListBox)sender);
}
