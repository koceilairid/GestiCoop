using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GestiCoop.UI;

public class EtudiantsViewModel : ViewModelBase
{
    // Les étudiants affichés (après la recherche et le filtre)
    public ObservableCollection<Etudiant> Etudiants { get; }
        = new ObservableCollection<Etudiant>();

    public ObservableCollection<string> Programmes { get; }
        = new ObservableCollection<string>
        {
            "Tous les programmes", "Informatique", "Génie logiciel", "Cybersécurité"
        };

    private string _programmeFiltre = "Tous les programmes";
    public string ProgrammeFiltre
    {
        get => _programmeFiltre;
        set { if (Set(ref _programmeFiltre, value)) AppliquerFiltre(); }
    }

    private string _recherche = string.Empty;
    public string Recherche
    {
        get => _recherche;
        set { if (Set(ref _recherche, value)) AppliquerFiltre(); }
    }

    public string NomUtilisateur => Session.Nom;
    public string RoleUtilisateur => Session.Role;
    public int NombreTotal => Donnees.Etudiants.Count;

    public ICommand AjouterCommand { get; }
    public ICommand ModifierCommand { get; }
    public ICommand SupprimerCommand { get; }

    public EtudiantsViewModel()
    {
        AjouterCommand = new RelayCommand(
            execute: _ => Ajouter(),
            canExecute: _ => Session.EstCoordonnateur);

        // p = l'étudiant de la ligne cliquée (envoyé par CommandParameter)
        ModifierCommand = new RelayCommand(
            execute: p => Modifier(p as Etudiant),
            canExecute: _ => Session.EstCoordonnateur);

        SupprimerCommand = new RelayCommand(
            execute: p => Supprimer(p as Etudiant),
            canExecute: _ => Session.EstCoordonnateur);

        AppliquerFiltre();
    }

    private void AppliquerFiltre()
    {
        Etudiants.Clear();
        foreach (var e in Donnees.Etudiants)
        {
            bool bonProgramme = ProgrammeFiltre == "Tous les programmes"
                                || e.Programme == ProgrammeFiltre;
            bool bonneRecherche = string.IsNullOrWhiteSpace(Recherche)
                || e.Nom.Contains(Recherche, StringComparison.OrdinalIgnoreCase)
                || e.Prenom.Contains(Recherche, StringComparison.OrdinalIgnoreCase);

            if (bonProgramme && bonneRecherche)
                Etudiants.Add(e);
        }
    }

    private void Ajouter()
    {
        var vm = new AjouterEtudiantVM();
        if (Navigation.OuvrirFormulaire(new Views.AjouterEtudiantWindow(), vm) && vm.Resultat != null)
        {
            Donnees.Etudiants.Add(vm.Resultat);
            Terminer();
        }
    }

    private void Modifier(Etudiant? e)
    {
        if (e == null) return;

        var vm = new AjouterEtudiantVM(e);
        if (Navigation.OuvrirFormulaire(new Views.AjouterEtudiantWindow(), vm))
            Terminer();
    }

    private void Supprimer(Etudiant? e)
    {
        if (e == null) return;

        if (Navigation.Confirmer($"Supprimer {e.Prenom} {e.Nom} et ses candidatures ?"))
        {
            Donnees.SupprimerEtudiant(e);
            Terminer();
        }
    }

    // Sauvegarde et met l'écran à jour après chaque changement
    private void Terminer()
    {
        Donnees.Sauvegarder();
        AppliquerFiltre();
        OnPropertyChanged(nameof(NombreTotal));
    }
}
