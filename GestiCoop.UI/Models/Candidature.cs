namespace GestiCoop.UI;

public class Candidature : ViewModelBase
{
    private Etudiant _etudiant = new Etudiant();
    public Etudiant Etudiant
    {
        get => _etudiant;
        set => Set(ref _etudiant, value);
    }

    private OffreStage _offre = new OffreStage();
    public OffreStage Offre
    {
        get => _offre;
        set => Set(ref _offre, value);
    }

    private DateTime _dateCandidature = DateTime.Today;
    public DateTime DateCandidature
    {
        get => _dateCandidature;
        set => Set(ref _dateCandidature, value);
    }

    private string _statut = "En attente";   // En attente, Acceptée ou Refusée
    public string Statut
    {
        get => _statut;
        set => Set(ref _statut, value);
    }
}
