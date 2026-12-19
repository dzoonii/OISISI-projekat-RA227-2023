using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views;

// Dijalog za dodavanje (postojeci == null) i izmenu posetioca.
// Dugme "Potvrdi" je aktivno samo kad su sva polja ispravno popunjena.
public partial class PosetilacDialog : Window
{
    private bool _spreman;
    private readonly Posetilac? _postojeci;

    public Posetilac Rezultat { get; private set; } = new Posetilac();
    public Adresa AdresaRezultat { get; private set; } = new Adresa();

    public PosetilacDialog(Posetilac? postojeci, Adresa? adresa, PosetilacDetalji? detalji)
    {
        InitializeComponent();
        _postojeci = postojeci;

        if (postojeci != null && adresa != null)
        {
            Title = "Izmena posetioca";
            TxtIme.Text = postojeci.Ime;
            TxtPrezime.Text = postojeci.Prezime;
            DpDatum.SelectedDate = postojeci.DatumRodjenja;
            TxtUlica.Text = adresa.Ulica;
            TxtBroj.Text = adresa.Broj;
            TxtGrad.Text = adresa.Grad;
            TxtDrzava.Text = adresa.Drzava;
            TxtTelefon.Text = postojeci.Telefon;
            TxtEmail.Text = postojeci.Email;
            TxtKartica.Text = postojeci.BrojClanskeKarte;
            TxtGodina.Text = postojeci.GodinaClanstva.ToString();
            CmbStatus.SelectedIndex = postojeci.Status == StatusPosetioca.V ? 1 : 0;
        }
        else
        {
            Title = "Dodavanje posetioca";
            CmbStatus.SelectedIndex = 0;
            // tabovi Kupljene i Zelje postoje samo pri izmeni
            TabKupljene.Visibility = Visibility.Collapsed;
            TabZelje.Visibility = Visibility.Collapsed;
        }

        if (detalji != null)
        {
            GridKupljene.ItemsSource = detalji.Kupljene;
            GridZelje.ItemsSource = detalji.Zelje;
            TxtZbir.Text = $"Prosečna ocena: {detalji.ProsecnaOcena:F2}    Ukupna potrošnja: {detalji.Ukupno:F2}";
        }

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
            !Prazno(TxtTelefon) && !Prazno(TxtKartica) &&
            TxtEmail.Text.Contains('@') &&
            DpDatum.SelectedDate.HasValue && DpDatum.SelectedDate.Value <= DateTime.Today &&
            int.TryParse(TxtGodina.Text, out int godina) && godina > 0 &&
            CmbStatus.SelectedIndex >= 0;

        BtnPotvrdi.IsEnabled = ispravno;
    }

    private void Tekst_Promenjen(object sender, TextChangedEventArgs e) => Validiraj();

    private void Izbor_Promenjen(object sender, SelectionChangedEventArgs e) => Validiraj();

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        Rezultat = new Posetilac
        {
            Id = _postojeci?.Id ?? 0,
            Ime = TxtIme.Text.Trim(),
            Prezime = TxtPrezime.Text.Trim(),
            DatumRodjenja = DpDatum.SelectedDate!.Value,
            Telefon = TxtTelefon.Text.Trim(),
            Email = TxtEmail.Text.Trim(),
            BrojClanskeKarte = TxtKartica.Text.Trim(),
            GodinaClanstva = int.Parse(TxtGodina.Text),
            Status = CmbStatus.SelectedIndex == 1 ? StatusPosetioca.V : StatusPosetioca.R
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
