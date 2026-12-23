using System.Security.Cryptography;

namespace GestiCoop.UI;

// Garde en mémoire la personne connectée et ce qu'elle a le droit de faire
public static class Session
{
    public static Compte? CompteActif { get; private set; }

    public static string Nom => CompteActif?.Nom ?? "";
    public static string Role => CompteActif?.Role ?? "";

    // Droits selon le rôle
    public static bool EstCoordonnateur => Role == "Coordonnateur";
    public static bool PeutGererOffres => EstCoordonnateur || Role == "Entreprise";
    public static bool PeutPostuler => EstCoordonnateur || Role == "Étudiant";

    // Retourne true si le matricule, le mot de passe et le rôle sont corrects
    public static bool Connecter(string matricule, string motDePasse, string role)
    {
        var compte = Donnees.Comptes.FirstOrDefault(
            c => c.Matricule == matricule.Trim() && c.Role == role);

        if (compte == null || Hacher(motDePasse, compte.Sel) != compte.MotDePasseHache)
            return false;

        CompteActif = compte;
        return true;
    }

    public static void Deconnecter() => CompteActif = null;

    public static Compte CreerCompte(string matricule, string nom, string role, string motDePasse)
    {
        string sel = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        return new Compte
        {
            Matricule = matricule,
            Nom = nom,
            Role = role,
            Sel = sel,
            MotDePasseHache = Hacher(motDePasse, sel)
        };
    }

    // Transforme le mot de passe en code impossible à relire
    private static string Hacher(string motDePasse, string sel)
        => Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
            motDePasse, Convert.FromBase64String(sel), 100_000, HashAlgorithmName.SHA256, 32));
}
