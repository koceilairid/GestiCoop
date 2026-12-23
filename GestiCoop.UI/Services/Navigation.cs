using System.Windows;
using System.Windows.Controls;
using GestiCoop.UI.Views;

namespace GestiCoop.UI;

// Ouvre les écrans et permet de passer de l'un à l'autre avec le menu
public static class Navigation
{
    // L'écran choisi dans le menu de gauche (null = tableau de bord)
    private static string? _prochain;

    // La fenêtre actuellement utilisée
    public static Window? FenetreActive
        => Application.Current.Windows.OfType<Window>().FirstOrDefault(f => f.IsActive);

    // Appelée par le tableau de bord
    public static void Ouvrir(string ecran, Window tableau)
    {
        _prochain = ecran;
        while (_prochain != null)
        {
            Window fenetre = Creer(_prochain);
            _prochain = null;
            fenetre.Owner = tableau;
            fenetre.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            fenetre.ShowDialog();   // attend la fermeture de l'écran
        }
        Donnees.Sauvegarder();
    }

    // Appelée quand on clique dans le menu de gauche d'un écran
    public static void ChoisirMenu(Window fenetre, ListBox menu)
    {
        if (!fenetre.IsLoaded) return;   // ignore la sélection de départ

        string? ecran = (menu.SelectedItem as ListBoxItem)?.Tag as string;
        _prochain = ecran == "Tableau" ? null : ecran;
        fenetre.Close();
    }

    // Ouvre un formulaire et retourne true si on a cliqué sur Enregistrer
    public static bool OuvrirFormulaire(Window formulaire, object vm)
    {
        formulaire.DataContext = vm;
        formulaire.Owner = FenetreActive;
        return formulaire.ShowDialog() == true;
    }

    public static bool Confirmer(string question)
        => MessageBox.Show(question, "GestiCoop",
            MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    private static Window Creer(string ecran) => ecran switch
    {
        "Offres" => new MainWindow(),
        "Etudiants" => new EtudiantsView(),
        "Entreprises" => new EntreprisesView(),
        "Candidatures" => new CandidaturesView(),
        "Rapports" => new RapportsView(),
        _ => throw new ArgumentException("Écran inconnu : " + ecran)
    };
}
