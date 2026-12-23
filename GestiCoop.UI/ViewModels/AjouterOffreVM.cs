using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GestiCoop.UI;

public class AjouterOffreVM : ViewModelBase
{
    // null = ajout, sinon l'offre à modifier
    private readonly OffreStage? _aModifier;

    public string TitreFenetre => _aModifier == null
        ? "Ajouter une offre de stage" : "Modifier une offre de stage";

    private string _titre = string.Empty;
    public string Titre
    {
        get => _titre;
        set => Set(ref _titre, value);
    }

    private string? _secteur;
    public string? Secteur
    {
        get => _secteur;
        set => Set(ref _secteur, value);
    }

    private int _dureeSemaines = 12;
    public int DureeSemaines
    {
        get => _dureeSemaines;
        set => Set(ref _dureeSemaines, value);
    }

    private DateTime? _dateLimite = DateTime.Today.AddMonths(1);
    public DateTime? DateLimite
    {
        get => _dateLimite;
        set => Set(ref _dateLimite, value);
    }

    private decimal _remuneration;
    public decimal Remuneration
    {
        get => _remuneration;
        set => Set(ref _remuneration, value);
    }

    private string _statut = "Ouvert";
    public string Statut
    {
        get => _statut;
        set => Set(ref _statut, value);
    }

    private Entreprise? _entreprise;
    public Entreprise? Entreprise
    {
        get => _entreprise;
        set => Set(ref _entreprise, value);
    }

    private string _description = string.Empty;
    public string Description
    {
        get => _description;
        set => Set(ref _description, value);
    }

    public ObservableCollection<string> Secteurs { get; }
        = new ObservableCollection<string> { "Informatique", "TI", "Design", "Technologie", "Santé", "Finance", "Éducation", "Autre" };

    public string[] Statuts { get; } = { "Ouvert", "En cours", "Fermé" };

    // Les entreprises viennent des données communes
    public ObservableCollection<Entreprise> Entreprises => Donnees.Entreprises;

    public OffreStage? Resultat { get; private set; }

    public ICommand EnregistrerCommand { get; }

    public AjouterOffreVM(OffreStage? aModifier = null)
    {
        _aModifier = aModifier;

        EnregistrerCommand = new RelayCommand(
            execute: p => Enregistrer(p as Window),
            canExecute: _ => PeutEnregistrer());

        if (aModifier == null) return;

        // Le secteur a pu être écrit à la main : on l'ajoute aux choix s'il manque
        if (aModifier.Secteur != "" && !Secteurs.Contains(aModifier.Secteur))
            Secteurs.Add(aModifier.Secteur);

        // Modification : on remplit le formulaire avec les valeurs actuelles
        Titre = aModifier.Titre;
        Secteur = aModifier.Secteur;
        DureeSemaines = aModifier.DureeSemaines;
        DateLimite = aModifier.DateLimite;
        Remuneration = aModifier.Remuneration;
        Statut = aModifier.Statut;
        Entreprise = aModifier.Entreprise;
        Description = aModifier.Description;
    }

    private bool PeutEnregistrer()
        => !string.IsNullOrWhiteSpace(Titre)
        && !string.IsNullOrEmpty(Secteur)
        && DateLimite != null
        && DateValide()
        && Remuneration >= 0;

    // Une date passée est refusée, sauf si c'est la date déjà enregistrée
    private bool DateValide()
        => DateLimite >= DateTime.Today || DateLimite == _aModifier?.DateLimite;

    private void Enregistrer(Window? fenetre)
    {
        var o = _aModifier ?? new OffreStage();
        o.Titre = Titre.Trim();
        o.Secteur = Secteur ?? "";
        o.DureeSemaines = DureeSemaines;
        o.DateLimite = DateLimite ?? DateTime.Today;
        o.Remuneration = Remuneration;
        o.Statut = Statut;
        o.Entreprise = Entreprise;
        o.Description = Description.Trim();

        Resultat = o;
        if (fenetre != null)
            fenetre.DialogResult = true;
    }
}