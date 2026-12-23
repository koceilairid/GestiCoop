namespace GestiCoop.UI;

// Un compte pour se connecter à l'application
public class Compte
{
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;   // Étudiant, Entreprise ou Coordonnateur

    // Le mot de passe n'est jamais enregistré en clair
    public string Sel { get; set; } = string.Empty;
    public string MotDePasseHache { get; set; } = string.Empty;
}
