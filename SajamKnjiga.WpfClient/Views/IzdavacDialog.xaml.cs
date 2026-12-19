using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views;

// Dijalog za dodavanje (postojeci == null) i izmenu izdavaca.
// U listi sefova su samo autori sa najmanje 5 godina iskustva.
public partial class IzdavacDialog : Window
{
    private bool _spreman;
    private readonly Izdavac? _postojeci;

    public Izdavac Rezultat { get; private set; } = new Izdavac();

    public IzdavacDialog(Izdavac? postojeci, List<Stavka> mogucSefovi)
    {
        InitializeComponent();
        _postojeci = postojeci;

        CmbSef.ItemsSource = mogucSefovi;

        if (postojeci != null)
        {
            Title = "Izmena izdavača";
            TxtSifra.Text = postojeci.Sifra;
            TxtNaziv.Text = postojeci.Naziv;
            CmbSef.SelectedValue = postojeci.SefId;
        }
        else
        {
            Title = "Dodavanje izdavača";
        }

        _spreman = true;
        Validiraj();
    }

    private void Validiraj()
    {
        if (!_spreman) return;

        BtnPotvrdi.IsEnabled =
            !string.IsNullOrWhiteSpace(TxtSifra.Text) &&
            !string.IsNullOrWhiteSpace(TxtNaziv.Text) &&
            CmbSef.SelectedValue != null;
    }

    private void Tekst_Promenjen(object sender, TextChangedEventArgs e) => Validiraj();

    private void Izbor_Promenjen(object sender, SelectionChangedEventArgs e) => Validiraj();

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        Rezultat = new Izdavac
        {
            Id = _postojeci?.Id ?? 0,
            Sifra = TxtSifra.Text.Trim(),
            Naziv = TxtNaziv.Text.Trim(),
            SefId = (int)CmbSef.SelectedValue!
        };
        DialogResult = true;
    }
}
