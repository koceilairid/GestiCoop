using System.Windows;
using System.Windows.Input;

namespace GestiCoop.UI;

public class AjouterEntrepriseVM : ViewModelBase
{
    // null = ajout, sinon l'entreprise à modifier
    private readonly Entreprise? _aModifier;

    public string TitreFenetre => _aModifier == null
        ? "Ajouter une entreprise" : "Modifier une entreprise";

    private string _nom = string.Empty;
    public string Nom
    {
        get => _nom;
        set => Set(ref _nom, value);
    }

    private string _siteWeb = string.Empty;
    public string SiteWeb
    {
        get => _siteWeb;
        set => Set(ref _siteWeb, value);
    }

    private string _secteur = string.Empty;
    public string Secteur
    {
        get => _secteur;
        set => Set(ref _secteur, value);
    }

    private string _adresse = string.Empty;
    public string Adresse
    {
        get => _adresse;
        set => Set(ref _adresse, value);
    }

    private string _contactNom = string.Empty;
    public string ContactNom
    {
        get => _contactNom;
        set => Set(ref _contactNom, value);
    }

    private string _contactCourriel = string.Empty;
    public string ContactCourriel
    {
        get => _contactCourriel;
        set => Set(ref _contactCourriel, value);
    }

    private string _contactTelephone = string.Empty;
    public string ContactTelephone
    {
        get => _contactTelephone;
        set => Set(ref _contactTelephone, value);
    }

    private string _contactTitre = string.Empty;
    public string ContactTitre
    {
        get => _contactTitre;
        set => Set(ref _contactTitre, value);
    }

    private int _postesOfferts = 1;
    public int PostesOfferts
    {
        get => _postesOfferts;
        set => Set(ref _postesOfferts, value);
    }

    private DateTime? _dateLimite = DateTime.Today.AddMonths(1);
    public DateTime? DateLimite
    {
        get => _dateLimite;
        set => Set(ref _dateLimite, value);
    }

    private string _statut = "Active";
    public string Statut
    {
        get => _statut;
        set => Set(ref _statut, value);
    }

    public string[] Statuts { get; } = { "Active", "Archivée" };

    public Entreprise? Resultat { get; private set; }

    public ICommand EnregistrerCommand { get; }

    public AjouterEntrepriseVM(Entreprise? aModifier = null)
    {
        _aModifier = aModifier;

        EnregistrerCommand = new RelayCommand(
            execute: p => Enregistrer(p as Window),
            canExecute: _ => PeutEnregistrer());

        if (aModifier == null) return;

        // Modification : on remplit le formulaire avec les valeurs actuelles
        Nom = aModifier.Nom;
        SiteWeb = aModifier.SiteWeb;
        Secteur = aModifier.Secteur;
        Adresse = aModifier.Adresse;
        ContactNom = aModifier.ContactNom;
        ContactCourriel = aModifier.ContactCourriel;
        ContactTelephone = aModifier.ContactTelephone;
        ContactTitre = aModifier.ContactTitre;
        PostesOfferts = aModifier.PostesOfferts;
        DateLimite = aModifier.DateLimite;
        Statut = aModifier.Statut;
    }

    private bool PeutEnregistrer()
        => !string.IsNullOrWhiteSpace(Nom)
        && !string.IsNullOrWhiteSpace(Secteur)
        && DateLimite != null
        && PostesOfferts > 0;

    private void Enregistrer(Window? fenetre)
    {
        var e = _aModifier ?? new Entreprise();
        e.Nom = Nom.Trim();
        e.SiteWeb = SiteWeb.Trim();
        e.Secteur = Secteur.Trim();
        e.Adresse = Adresse.Trim();
        e.ContactNom = ContactNom.Trim();
        e.ContactCourriel = ContactCourriel.Trim();
        e.ContactTelephone = ContactTelephone.Trim();
        e.ContactTitre = ContactTitre.Trim();
        e.PostesOfferts = PostesOfferts;
        e.DateLimite = DateLimite ?? DateTime.Today;
        e.Statut = Statut;

        Resultat = e;
        if (fenetre != null)
            fenetre.DialogResult = true;
    }
}
