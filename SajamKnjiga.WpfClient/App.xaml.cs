using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using SajamKnjiga.Core.Services;
using SajamKnjiga.WpfClient.Views;

namespace SajamKnjiga.WpfClient;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Da se datumi i brojevi u tabelama prikazuju po podesavanjima racunara.
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

        try
        {
            // Servis ucitava podatke iz fajlova (deserijalizacija) pri pokretanju.
            var servis = new SajamService();
            new MainWindow(servis).Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Greska pri ucitavanju podataka: " + ex.Message, "Sajam knjiga",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }
}
