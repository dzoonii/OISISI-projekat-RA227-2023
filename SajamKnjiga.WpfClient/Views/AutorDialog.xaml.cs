using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views;

// Dijalog za dodavanje (postojeci == null) i izmenu autora.
public partial class AutorDialog : Window
{
    private bool _spreman;
    private readonly Autor? _postojeci;

    public Autor Rezultat { get; private set; } = new Autor();
    public Adresa AdresaRezultat { get; private set; } = new Adresa();

    public AutorDialog(Autor? postojeci, Adresa? adresa, List<KnjigaAutoraRed>? knjige)
    {
        InitializeComponent();
        _postojeci = postojeci;

        if (postojeci != null && adresa != null)
        {
            Title = "Izmena autora";
            TxtIme.Text = postojeci.Ime;
            TxtPrezime.Text = postojeci.Prezime;
            DpDatum.SelectedDate = postojeci.DatumRodjenja;
            TxtUlica.Text = adresa.Ulica;
            TxtBroj.Text = adresa.Broj;
            TxtGrad.Text = adresa.Grad;
            TxtDrzava.Text = adresa.Drzava;
            TxtTelefon.Text = postojeci.Telefon;
            TxtEmail.Text = postojeci.Email;
            TxtLicna.Text = postojeci.BrojLicneKarte;
            TxtIskustvo.Text = postojeci.GodineIskustva.ToString();
        }
        else
        {
            Title = "Dodavanje autora";
            TabKnjige.Visibility = Visibility.Collapsed;   // tab Knjige postoji samo pri izmeni
        }

        if (knjige != null) GridKnjige.ItemsSource = knjige;

        _spreman = true;
        Validiraj();
    }

    private static bool Prazno(TextBox t) => string.IsNullOrWhiteSpace(t.Text);

    private void Validiraj()
    {
        if (!_spreman) return;

        bool ispravno =
            !Prazno(TxtIme) && !Prazno(TxtPrezime) &&
            !Prazno(TxtUlica) && !Prazno(TxtBroj) && !Prazno(TxtGrad) && !Prazno(TxtDrzava) &&
            !Prazno(TxtTelefon) && !Prazno(TxtLicna) &&
            TxtEmail.Text.Contains('@') &&
            DpDatum.SelectedDate.HasValue && DpDatum.SelectedDate.Value <= DateTime.Today &&
            int.TryParse(TxtIskustvo.Text, out int iskustvo) && iskustvo >= 0;

        BtnPotvrdi.IsEnabled = ispravno;
    }

    private void Tekst_Promenjen(object sender, TextChangedEventArgs e) => Validiraj();

    private void Izbor_Promenjen(object sender, SelectionChangedEventArgs e) => Validiraj();

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        Rezultat = new Autor
        {
            Id = _postojeci?.Id ?? 0,
            Ime = TxtIme.Text.Trim(),
            Prezime = TxtPrezime.Text.Trim(),
            DatumRodjenja = DpDatum.SelectedDate!.Value,
            Telefon = TxtTelefon.Text.Trim(),
            Email = TxtEmail.Text.Trim(),
            BrojLicneKarte = TxtLicna.Text.Trim(),
            GodineIskustva = int.Parse(TxtIskustvo.Text)
        };
        AdresaRezultat = new Adresa
        {
            Ulica = TxtUlica.Text.Trim(),
            Broj = TxtBroj.Text.Trim(),
            Grad = TxtGrad.Text.Trim(),
            Drzava = TxtDrzava.Text.Trim()
        };
        DialogResult = true;
    }
}
