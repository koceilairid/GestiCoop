using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace GestiCoop.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    // Avant le premier écran : on charge les données
    protected override void OnStartup(StartupEventArgs e)
    {
        // Utilise la langue de Windows, pour écrire 15,50 et non 15.50
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(
                XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

        Donnees.Charger();
        base.OnStartup(e);
    }

    // À la fermeture : on sauvegarde
    protected override void OnExit(ExitEventArgs e)
    {
        Donnees.Sauvegarder();
        base.OnExit(e);
    }
}
