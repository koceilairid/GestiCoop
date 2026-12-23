namespace GestiCoop.UI;

public class Entreprise : ViewModelBase
{
    // --- Identification ---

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

    // --- Personne-contact ---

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

    // --- Offres de stage ---

    private int _postesOfferts = 1;
    public int PostesOfferts
    {
        get => _postesOfferts;
        set => Set(ref _postesOfferts, value);
    }

    private DateTime _dateLimite = DateTime.Today.AddMonths(1);
    public DateTime DateLimite
    {
        get => _dateLimite;
        set => Set(ref _dateLimite, value);
    }

    private string _statut = "Active";   // Active ou Archivée
    public string Statut
    {
        get => _statut;
        set => Set(ref _statut, value);
    }
}
