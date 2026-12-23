using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GestiCoop.UI;

public class EntreprisesViewModel : ViewModelBase
{
    // Les entreprises affichées (après la recherche et le filtre)
    public ObservableCollection<Entreprise> Entreprises { get; }
        = new ObservableCollection<Entreprise>();

    public string[] Statuts { get; } = { "Toutes (statuts)", "Active", "Archivée" };

    private string _statutFiltre = "Toutes (statuts)";
    public string StatutFiltre
    {
        get => _statutFiltre;
        set { if (Set(ref _statutFiltre, value)) AppliquerFiltre(); }
    }

    private string _recherche = string.Empty;
    public string Recherche
    {
        get => _recherche;
        set { if (Set(ref _recherche, value)) AppliquerFiltre(); }
    }

    private Entreprise? _entrepriseSelectionnee;
    public Entreprise? EntrepriseSelectionnee
    {
        get => _entrepriseSelectionnee;
        set => Set(ref _entrepriseSelectionnee, value);
    }

    public ICommand AjouterCommand { get; }
    public ICommand VoirCommand { get; }
    public ICommand ModifierCommand { get; }
    public ICommand SupprimerCommand { get; }
    public ICommand ExporterCommand { get; }

    public EntreprisesViewModel()
    {
        AjouterCommand = new RelayCommand(
            execute: _ => Ajouter(),
            canExecute: _ => Session.EstCoordonnateur);

        // p = l'entreprise de la ligne cliquée (envoyée par CommandParameter)
        VoirCommand = new RelayCommand(p => Voir(p as Entreprise));

        ModifierCommand = new RelayCommand(
            execute: p => Modifier(p as Entreprise),
            canExecute: _ => Session.EstCoordonnateur);

        SupprimerCommand = new RelayCommand(
            execute: p => Supprimer(p as Entreprise),
            canExecute: _ => Session.EstCoordonnateur);

        ExporterCommand = new RelayCommand(
            execute: _ => ExportCsv.Exporter("entreprises.csv", LignesExport()),
            canExecute: _ => Entreprises.Count > 0);

        AppliquerFiltre();
    }

    private void AppliquerFiltre()
    {
        Entreprises.Clear();
        foreach (var e in Donnees.Entreprises)
        {
            bool bonStatut = StatutFiltre == "Toutes (statuts)" || e.Statut == StatutFiltre;
            bool bonneRecherche = string.IsNullOrWhiteSpace(Recherche)
                || e.Nom.Contains(Recherche.Trim(), StringComparison.OrdinalIgnoreCase)
                || e.Secteur.Contains(Recherche.Trim(), StringComparison.OrdinalIgnoreCase)
                || e.ContactNom.Contains(Recherche.Trim(), StringComparison.OrdinalIgnoreCase);

            if (bonStatut && bonneRecherche)
                Entreprises.Add(e);
        }
    }

    private void Ajouter()
    {
        var vm = new AjouterEntrepriseVM();
        if (Navigation.OuvrirFormulaire(new Views.AjouterEntrepriseWindow(), vm) && vm.Resultat != null)
        {
            Donnees.Entreprises.Add(vm.Resultat);
            Donnees.Sauvegarder();
            AppliquerFiltre();
            EntrepriseSelectionnee = vm.Resultat;
        }
    }

    private void Voir(Entreprise? e)
    {
        if (e == null) return;

        MessageBox.Show(
            $"Secteur : {e.Secteur}\n" +
            $"Site web : {e.SiteWeb}\n" +
            $"Adresse : {e.Adresse}\n\n" +
            $"Contact : {e.ContactNom}\n" +
            $"Titre : {e.ContactTitre}\n" +
            $"Courriel : {e.ContactCourriel}\n" +
            $"Téléphone : {e.ContactTelephone}\n\n" +
            $"Postes offerts : {e.PostesOfferts}\n" +
            $"Date limite : {e.DateLimite:yyyy-MM-dd}\n" +
            $"Statut : {e.Statut}",
            e.Nom, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Modifier(Entreprise? e)
    {
        if (e == null) return;

        var vm = new AjouterEntrepriseVM(e);
        if (Navigation.OuvrirFormulaire(new Views.AjouterEntrepriseWindow(), vm))
        {
            Donnees.Sauvegarder();
            AppliquerFiltre();
        }
    }

    private void Supprimer(Entreprise? e)
    {
        if (e == null) return;

        if (Navigation.Confirmer($"Supprimer l'entreprise « {e.Nom} » ?"))
        {
            Donnees.SupprimerEntreprise(e);
            AppliquerFiltre();
        }
    }

    // La première ligne contient les titres des colonnes
    public IEnumerable<string[]> LignesExport()
    {
        yield return new[] { "Nom", "Secteur", "Site web", "Contact", "Postes", "Date limite", "Statut" };
        foreach (var e in Entreprises)
            yield return new[] { e.Nom, e.Secteur, e.SiteWeb, e.ContactNom,
                e.PostesOfferts.ToString(), e.DateLimite.ToString("yyyy-MM-dd"), e.Statut };
    }
}
