using System.Windows;

namespace GestiCoop.UI.Views;

public partial class TableauDeBord : Window
{
    private readonly TableauDeBordViewModel _vm = new TableauDeBordViewModel();

    public TableauDeBord()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    // ouvre l'écran indiqué dans le Tag du bouton cliqué
    private void Menu_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement bouton && bouton.Tag is string ecran)
        {
            Navigation.Ouvrir(ecran, this);
            _vm.Actualiser();
        }
    }

    // retourne à l'écran de connexion
    private void SeDeconnecter_Click(object sender, RoutedEventArgs e)
    {
        Session.Deconnecter();

        var login = new Login();
        Application.Current.MainWindow = login;
        login.Show();
        Close();
    }
}
