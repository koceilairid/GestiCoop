using System.Windows;

namespace GestiCoop.UI.Views;

public partial class Login : Window
{
    public Login()
    {
        InitializeComponent();
        DataContext = new TableauDeBordViewModel();   // pour les chiffres à gauche
    }

    // vérifie le compte, ouvre le tableau de bord et ferme la connexion
    private void SeConnecter_Click(object sender, RoutedEventArgs e)
    {
        string role = "Étudiant";
        if (RoleEntreprise.IsChecked == true) role = "Entreprise";
        if (RoleCoordonnateur.IsChecked == true) role = "Coordonnateur";

        if (!Session.Connecter(ChampMatricule.Text, ChampMotDePasse.Password, role))
        {
            MessageErreur.Text = "Matricule, mot de passe ou rôle incorrect.";
            ChampMotDePasse.Clear();
            return;
        }

        var tableau = new TableauDeBord();
        Application.Current.MainWindow = tableau;
        tableau.Show();
        Close();
    }
}
