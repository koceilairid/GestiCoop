namespace GestiCoop.UI;

// Hérite de ViewModelBase pour que la liste se mette à jour après une modification
public class Etudiant : ViewModelBase
{
    private string _nom = string.Empty;
    public string Nom
    {
        get => _nom;
        set => Set(ref _nom, value);
    }

    private string _prenom = string.Empty;
    public string Prenom
    {
        get => _prenom;
        set => Set(ref _prenom, value);
    }

    private string _programme = string.Empty;
    public string Programme
    {
        get => _programme;
        set => Set(ref _programme, value);
    }

    private string _courriel = string.Empty;
    public string Courriel
    {
        get => _courriel;
        set => Set(ref _courriel, value);
    }

    private string _numero = string.Empty;
    public string Numero
    {
        get => _numero;
        set => Set(ref _numero, value);
    }
}
