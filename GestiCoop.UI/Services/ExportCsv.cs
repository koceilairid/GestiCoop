using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace GestiCoop.UI;

// Enregistre une liste dans un fichier CSV (s'ouvre dans Excel)
public static class ExportCsv
{
    public static void Exporter(string nomFichier, IEnumerable<string[]> lignes)
    {
        var dialogue = new SaveFileDialog
        {
            FileName = nomFichier,
            DefaultExt = ".csv",
            Filter = "Fichier CSV (*.csv)|*.csv"
        };
        if (dialogue.ShowDialog() != true) return;

        try
        {
            // UTF-8 avec BOM : Excel affiche bien les accents
            File.WriteAllText(dialogue.FileName, Construire(lignes), new UTF8Encoding(true));
            MessageBox.Show("Export terminé.", "GestiCoop",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("L'export a échoué : " + ex.Message, "GestiCoop",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public static string Construire(IEnumerable<string[]> lignes)
    {
        var texte = new StringBuilder();
        foreach (var ligne in lignes)
            texte.AppendLine(string.Join(";", ligne.Select(Proteger)));
        return texte.ToString();
    }

    // Met la valeur entre guillemets pour que « ; » ne coupe pas la colonne
    private static string Proteger(string valeur)
        => "\"" + valeur.Replace("\"", "\"\"") + "\"";
}
