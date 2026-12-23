using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace GestiCoop.UI;

// Ce qui est écrit dans le fichier JSON
public class ContenuFichier
{
    public List<Compte> Comptes { get; set; } = new List<Compte>();
    public List<Etudiant> Etudiants { get; set; } = new List<Etudiant>();
    public List<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
    public List<OffreStage> Offres { get; set; } = new List<OffreStage>();
    public List<Candidature> Candidatures { get; set; } = new List<Candidature>();
}

// Les données communes à tous les écrans, sauvegardées dans un fichier JSON
public static class Donnees
{
    public static List<Compte> Comptes { get; } = new List<Compte>();
    public static ObservableCollection<Etudiant> Etudiants { get; } = new ObservableCollection<Etudiant>();
    public static ObservableCollection<Entreprise> Entreprises { get; } = new ObservableCollection<Entreprise>();
    public static ObservableCollection<OffreStage> Offres { get; } = new ObservableCollection<OffreStage>();
    public static ObservableCollection<Candidature> Candidatures { get; } = new ObservableCollection<Candidature>();

    // C:\Users\...\AppData\Roaming\GestiCoop\donnees.json
    public static string Fichier { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GestiCoop", "donnees.json");

    // Preserve : une candidature garde un lien vers son étudiant et son offre
    // au lieu d'en enregistrer une copie
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,
        ReferenceHandler = ReferenceHandler.Preserve
    };

    public static void Charger()
    {
        if (!File.Exists(Fichier))
        {
            Remplir(DonneesExemple.Creer());
            Sauvegarder();
            return;
        }

        try
        {
            var contenu = JsonSerializer.Deserialize<ContenuFichier>(
                File.ReadAllText(Fichier), Options);
            Remplir(contenu ?? DonneesExemple.Creer());
        }
        catch (JsonException)
        {
            // Fichier abîmé : on en garde une copie avant de repartir des exemples
            string copie = Fichier + ".abime";
            File.Copy(Fichier, copie, overwrite: true);
            Remplir(DonneesExemple.Creer());
            MessageBox.Show("Le fichier de données est illisible. Une copie a été gardée ici :\n" + copie,
                "GestiCoop", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    public static void Sauvegarder()
    {
        var contenu = new ContenuFichier
        {
            Comptes = Comptes.ToList(),
            Etudiants = Etudiants.ToList(),
            Entreprises = Entreprises.ToList(),
            Offres = Offres.ToList(),
            Candidatures = Candidatures.ToList()
        };

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Fichier)!);

            // On écrit d'abord un fichier temporaire pour ne jamais abîmer le vrai
            string temporaire = Fichier + ".tmp";
            File.WriteAllText(temporaire, JsonSerializer.Serialize(contenu, Options));
            File.Move(temporaire, Fichier, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("La sauvegarde a échoué : " + ex.Message,
                "GestiCoop", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // --- Suppressions : on enlève aussi ce qui dépend de l'élément ---

    public static void SupprimerEtudiant(Etudiant e)
    {
        foreach (var c in Candidatures.Where(c => c.Etudiant == e).ToList())
            Candidatures.Remove(c);
        Etudiants.Remove(e);
        Sauvegarder();
    }

    public static void SupprimerOffre(OffreStage o)
    {
        foreach (var c in Candidatures.Where(c => c.Offre == o).ToList())
            Candidatures.Remove(c);
        Offres.Remove(o);
        Sauvegarder();
    }

    public static void SupprimerEntreprise(Entreprise e)
    {
        // L'offre reste, mais elle n'est plus liée à l'entreprise
        foreach (var o in Offres.Where(o => o.Entreprise == e))
            o.Entreprise = null;
        Entreprises.Remove(e);
        Sauvegarder();
    }

    private static void Remplir(ContenuFichier contenu)
    {
        Comptes.Clear();
        Etudiants.Clear();
        Entreprises.Clear();
        Offres.Clear();
        Candidatures.Clear();

        foreach (var x in contenu.Comptes) Comptes.Add(x);
        foreach (var x in contenu.Etudiants) Etudiants.Add(x);
        foreach (var x in contenu.Entreprises) Entreprises.Add(x);
        foreach (var x in contenu.Offres) Offres.Add(x);
        foreach (var x in contenu.Candidatures) Candidatures.Add(x);
    }
}
