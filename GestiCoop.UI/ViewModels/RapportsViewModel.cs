using System.Windows.Input;

namespace GestiCoop.UI;

// Une ligne du rapport
public class LigneRapport
{
    public string Categorie { get; set; } = string.Empty;
    public string Element { get; set; } = string.Empty;
    public int Nombre { get; set; }
}

public class RapportsViewModel : ViewModelBase
{
    public List<LigneRapport> Lignes { get; } = new List<LigneRapport>();

    public ICommand ExporterCommand { get; }

    public RapportsViewModel()
    {
        Compter("Étudiants par programme", Donnees.Etudiants.Select(e => e.Programme));
        Compter("Entreprises par statut", Donnees.Entreprises.Select(e => e.Statut));
        Compter("Offres par statut", Donnees.Offres.Select(o => o.Statut));
        Compter("Candidatures par statut", Donnees.Candidatures.Select(c => c.Statut));

        ExporterCommand = new RelayCommand(
            _ => ExportCsv.Exporter("rapport.csv", LignesExport()));
    }

    // Regroupe les valeurs identiques et compte chaque groupe
    private void Compter(string categorie, IEnumerable<string> valeurs)
    {
        foreach (var groupe in valeurs.GroupBy(v => v).OrderBy(g => g.Key))
            Lignes.Add(new LigneRapport { Categorie = categorie, Element = groupe.Key, Nombre = groupe.Count() });
    }

    public IEnumerable<string[]> LignesExport()
    {
        yield return new[] { "Catégorie", "Élément", "Nombre" };
        foreach (var l in Lignes)
            yield return new[] { l.Categorie, l.Element, l.Nombre.ToString() };
    }
}
