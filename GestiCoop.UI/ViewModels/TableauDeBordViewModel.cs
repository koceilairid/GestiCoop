namespace GestiCoop.UI;

// Les vrais chiffres du tableau de bord et de l'écran de connexion
public class TableauDeBordViewModel : ViewModelBase
{
    public int NombreEtudiants => Donnees.Etudiants.Count;
    public int NombreOffres => Donnees.Offres.Count;
    public int NombreEntreprises => Donnees.Entreprises.Count;
    public int NombreCandidatures => Donnees.Candidatures.Count;

    public string NomUtilisateur => Session.Nom;
    public string RoleUtilisateur => Session.Role;

    // À appeler quand on revient d'un autre écran
    public void Actualiser()
    {
        OnPropertyChanged(nameof(NombreEtudiants));
        OnPropertyChanged(nameof(NombreOffres));
        OnPropertyChanged(nameof(NombreEntreprises));
        OnPropertyChanged(nameof(NombreCandidatures));
    }
}
