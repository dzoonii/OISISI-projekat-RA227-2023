using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views;

// Dijalog za dodavanje (postojeca == null) i izmenu knjige.
public partial class KnjigaDialog : Window
{
    private bool _spreman;
    private readonly Knjiga? _postojeca;

    public Knjiga Rezultat { get; private set; } = new Knjiga();

    public KnjigaDialog(Knjiga? postojeca, List<Stavka> izdavaci, List<Stavka> autori)
    {
        InitializeComponent();
        _postojeca = postojeca;

        CmbIzdavac.ItemsSource = izdavaci;
        CmbAutor.ItemsSource = autori;

        if (postojeca != null)
        {
            Title = "Izmena knjige";
            TxtIsbn.Text = postojeca.Isbn;
            TxtNaziv.Text = postojeca.Naziv;
            TxtZanr.Text = postojeca.Zanr;
            TxtGodina.Text = postojeca.GodinaIzdanja.ToString();
            TxtCena.Text = postojeca.Cena.ToString(CultureInfo.InvariantCulture);
            TxtStrane.Text = postojeca.BrojStrana.ToString();
            CmbIzdavac.SelectedValue = postojeca.IzdavacId;
            if (postojeca.AutoriIds.Count > 0) CmbAutor.SelectedValue = postojeca.AutoriIds[0];
        }
        else
        {
            Title = "Dodavanje knjige";
        }

        _spreman = true;
        Validiraj();
    }

    private static bool Prazno(TextBox t) => string.IsNullOrWhiteSpace(t.Text);

    // Cena se unosi sa tackom ili zarezom (npr. 1500.50 ili 1500,50).
    private static bool TryCena(string tekst, out decimal cena)
    {
        return decimal.TryParse(tekst.Trim().Replace(',', '.'), NumberStyles.Number,
            CultureInfo.InvariantCulture, out cena) && cena >= 0;
    }

    private void Validiraj()
    {
        if (!_spreman) return;

        bool ispravno =
            !Prazno(TxtIsbn) && !Prazno(TxtNaziv) && !Prazno(TxtZanr) &&
            int.TryParse(TxtGodina.Text, out int godina) && godina >= 1000 && godina <= DateTime.Today.Year + 1 &&
            TryCena(TxtCena.Text, out _) &&
            int.TryParse(TxtStrane.Text, out int strane) && strane > 0 &&
            CmbIzdavac.SelectedValue != null &&
            CmbAutor.SelectedValue != null;

        BtnPotvrdi.IsEnabled = ispravno;
    }

    private void Tekst_Promenjen(object sender, TextChangedEventArgs e) => Validiraj();

    private void Izbor_Promenjen(object sender, SelectionChangedEventArgs e) => Validiraj();

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        TryCena(TxtCena.Text, out decimal cena);
        Rezultat = new Knjiga
        {
            Id = _postojeca?.Id ?? 0,
            Isbn = TxtIsbn.Text.Trim(),
            Naziv = TxtNaziv.Text.Trim(),
            Zanr = TxtZanr.Text.Trim(),
            GodinaIzdanja = int.Parse(TxtGodina.Text),
            Cena = cena,
            BrojStrana = int.Parse(TxtStrane.Text),
            IzdavacId = (int)CmbIzdavac.SelectedValue!,
            AutoriIds = new List<int> { (int)CmbAutor.SelectedValue! }
        };
        DialogResult = true;
    }
}
