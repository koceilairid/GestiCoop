using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GestiCoop.UI;

public class AjouterCandidatureVM : ViewModelBase
{
    // null = ajout, sinon la candidature à modifier
    private readonly Candidature? _aModifier;

    public string TitreFenetre => _aModifier == null
        ? "Ajouter une candidature" : "Modifier une candidature";

    // Les listes de choix (données communes)
    public ObservableCollection<Etudiant> Etudiants => Donnees.Etudiants;
    public ObservableCollection<OffreStage> Offres { get; }
        = new ObservableCollection<OffreStage>();

    public ObservableCollection<string> Statuts { get; }
        = new ObservableCollection<string> { "En attente", "Acceptée", "Refusée" };

    private Etudiant? _etudiantChoisi;
    public Etudiant? EtudiantChoisi
    {
        get => _etudiantChoisi;
        set => Set(ref _etudiantChoisi, value);
    }

    private OffreStage? _offreChoisie;
    public OffreStage? OffreChoisie
    {
        get => _offreChoisie;
        set => Set(ref _offreChoisie, value);
    }

    private DateTime? _dateCandidature = DateTime.Today;
    public DateTime? DateCandidature
    {
        get => _dateCandidature;
        set => Set(ref _dateCandidature, value);
    }

    private string _statut = "En attente";
    public string Statut
    {
        get => _statut;
        set => Set(ref _statut, value);
    }

    public Candidature? Resultat { get; private set; }

    public ICommand EnregistrerCommand { get; }

    public AjouterCandidatureVM(Candidature? aModifier = null)
    {
        _aModifier = aModifier;

        // On propose les offres ouvertes, plus celle déjà choisie
        foreach (var o in Donnees.Offres)
        {
            if (o.Statut == "Ouvert" || o == aModifier?.Offre)
                Offres.Add(o);
        }

        EnregistrerCommand = new RelayCommand(
            execute: p => Enregistrer(p as Window),
            canExecute: _ => PeutEnregistrer());

        if (aModifier == null) return;

        // Modification : on remplit le formulaire avec les valeurs actuelles
        EtudiantChoisi = aModifier.Etudiant;
        OffreChoisie = aModifier.Offre;
        DateCandidature = aModifier.DateCandidature;
        Statut = aModifier.Statut;
    }

    private bool PeutEnregistrer()
        => EtudiantChoisi != null
        && OffreChoisie != null
        && DateCandidature != null;

    // Un étudiant ne peut pas postuler deux fois à la même offre
    public bool ExisteDeja()
        => Donnees.Candidatures.Any(c => c != _aModifier
            && c.Etudiant == EtudiantChoisi
            && c.Offre == OffreChoisie);

    private void Enregistrer(Window? fenetre)
    {
        if (ExisteDeja())
        {
            MessageBox.Show("Cet étudiant a déjà postulé à cette offre.",
                "GestiCoop", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var c = _aModifier ?? new Candidature();
        c.Etudiant = EtudiantChoisi!;
        c.Offre = OffreChoisie!;
        c.DateCandidature = DateCandidature ?? DateTime.Today;
        c.Statut = Statut;

        Resultat = c;
        if (fenetre != null)
            fenetre.DialogResult = true;
    }
}