using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GestiCoop.UI;

public class OffreListeViewModel : ViewModelBase
{
    public ObservableCollection<OffreStage> Offres => Donnees.Offres;

    public string[] Statuts { get; } = { "Ouvert", "En cours", "Fermé" };

    // Le détail à droite est modifiable seulement si le rôle le permet
    public bool PeutModifier => Session.PeutGererOffres;

    private OffreStage? _offreSelectionnee;
    public OffreStage? OffreSelectionnee
    {
        get => _offreSelectionnee;
        set => Set(ref _offreSelectionnee, value);
    }

    public ICommand AjouterCommand { get; }
    public ICommand ModifierCommand { get; }
    public ICommand SupprimerCommand { get; }

    public OffreListeViewModel()
    {
        AjouterCommand = new RelayCommand(
            execute: _ => Ajouter(),
            canExecute: _ => PeutModifier);

        ModifierCommand = new RelayCommand(
            execute: _ => Modifier(),
            canExecute: _ => PeutModifier && OffreSelectionnee != null);

        SupprimerCommand = new RelayCommand(
            execute: _ => Supprimer(),
            canExecute: _ => PeutModifier && OffreSelectionnee != null);
    }

    private void Ajouter()
    {
        var vm = new AjouterOffreVM();
        if (Navigation.OuvrirFormulaire(new FormulaireOffre(), vm) && vm.Resultat != null)
        {
            Offres.Add(vm.Resultat);
            OffreSelectionnee = vm.Resultat;
            Donnees.Sauvegarder();
        }
    }

    private void Modifier()
    {
        var vm = new AjouterOffreVM(OffreSelectionnee);
        if (Navigation.OuvrirFormulaire(new FormulaireOffre(), vm))
            Donnees.Sauvegarder();
    }

    private void Supprimer()
    {
        if (OffreSelectionnee == null) return;

        if (Navigation.Confirmer($"Supprimer l'offre « {OffreSelectionnee.Titre} » et ses candidatures ?"))
            Donnees.SupprimerOffre(OffreSelectionnee);
    }
}
