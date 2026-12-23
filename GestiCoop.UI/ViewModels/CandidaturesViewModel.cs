using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GestiCoop.UI;

public class CandidaturesViewModel : ViewModelBase
{
    public ObservableCollection<Candidature> Candidatures => Donnees.Candidatures;

    private Candidature? _candidatureSelectionnee;
    public Candidature? CandidatureSelectionnee
    {
        get => _candidatureSelectionnee;
        set => Set(ref _candidatureSelectionnee, value);
    }

    public ICommand AjouterCommand { get; }
    public ICommand ModifierCommand { get; }
    public ICommand SupprimerCommand { get; }

    public CandidaturesViewModel()
    {
        AjouterCommand = new RelayCommand(
            execute: _ => Ajouter(),
            canExecute: _ => Session.PeutPostuler);

        // Seul le coordonnateur change le statut ou supprime
        ModifierCommand = new RelayCommand(
            execute: _ => Modifier(),
            canExecute: _ => Session.EstCoordonnateur && CandidatureSelectionnee != null);

        SupprimerCommand = new RelayCommand(
            execute: _ => Supprimer(),
            canExecute: _ => Session.EstCoordonnateur && CandidatureSelectionnee != null);
    }

    private void Ajouter()
    {
        var vm = new AjouterCandidatureVM();
        if (Navigation.OuvrirFormulaire(new Views.AjouterCandidatureWindow(), vm) && vm.Resultat != null)
        {
            Candidatures.Add(vm.Resultat);
            CandidatureSelectionnee = vm.Resultat;
            Donnees.Sauvegarder();
        }
    }

    private void Modifier()
    {
        var vm = new AjouterCandidatureVM(CandidatureSelectionnee);
        if (Navigation.OuvrirFormulaire(new Views.AjouterCandidatureWindow(), vm))
            Donnees.Sauvegarder();
    }

    private void Supprimer()
    {
        if (CandidatureSelectionnee == null) return;

        if (Navigation.Confirmer("Supprimer cette candidature ?"))
        {
            Candidatures.Remove(CandidatureSelectionnee);
            Donnees.Sauvegarder();
        }
    }
}
