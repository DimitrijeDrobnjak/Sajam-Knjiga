using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

// Polja za unos posetioca. Koristi je dijalog za dodavanje, a kasnije i dijalog za izmenu.
// Posle svake promene proveri sva polja; neispravno polje (koje je korisnik vec dirao)
// dobije crveni okvir i tooltip sa porukom, a JeValidna kaze da li sme da se potvrdi.
public partial class PosetilacForma : UserControl {
    private readonly HashSet<Control> _dirana = new HashSet<Control>();

    public event Action? ValidnostPromenjena;

    public bool JeValidna { get; private set; }

    public PosetilacForma() {
        InitializeComponent();
        StatusPolje.ItemsSource = Enum.GetValues<StatusPosetioca>();
        StatusPolje.SelectedIndex = 0;
    }

    public void Popuni(Posetilac p) {
        KartaPolje.Text = p.BrojClanskeKarte;
        ImePolje.Text = p.Ime;
        PrezimePolje.Text = p.Prezime;
        DatumPolje.SelectedDate = p.DatumRodjenja;
        UlicaPolje.Text = p.Adresa?.Ulica ?? "";
        BrojPolje.Text = p.Adresa?.Broj ?? "";
        GradPolje.Text = p.Adresa?.Grad ?? "";
        DrzavaPolje.Text = p.Adresa?.Drzava ?? "";
        TelefonPolje.Text = p.Telefon;
        EmailPolje.Text = p.Email;
        GodinaPolje.Text = p.GodinaClanstva.ToString();
        StatusPolje.SelectedItem = p.Status;

        // Pri izmeni su sva polja vec popunjena, pa greske odmah treba da se vide.
        foreach (Control polje in new Control[] { KartaPolje, ImePolje, PrezimePolje, DatumPolje, UlicaPolje,
                     BrojPolje, GradPolje, DrzavaPolje, TelefonPolje, EmailPolje, GodinaPolje, StatusPolje })
            _dirana.Add(polje);
        Proveri();
    }

    public Posetilac NapraviPosetioca() {
        return new Posetilac {
            BrojClanskeKarte = KartaPolje.Text.Trim(),
            Ime = ImePolje.Text.Trim(),
            Prezime = PrezimePolje.Text.Trim(),
            DatumRodjenja = DatumPolje.SelectedDate!.Value,
            Telefon = TelefonPolje.Text.Trim(),
            Email = EmailPolje.Text.Trim(),
            GodinaClanstva = int.Parse(GodinaPolje.Text.Trim()),
            Status = (StatusPosetioca)StatusPolje.SelectedItem
        };
    }

    public Adresa NapraviAdresu() {
        return new Adresa {
            Ulica = UlicaPolje.Text.Trim(),
            Broj = BrojPolje.Text.Trim(),
            Grad = GradPolje.Text.Trim(),
            Drzava = DrzavaPolje.Text.Trim()
        };
    }

    private void Polje_Promenjeno(object sender, RoutedEventArgs e) {
        if (sender is Control polje)
            _dirana.Add(polje);
        Proveri();
    }

    // Pravila su iz Core.Utils.Validator (isti kao u konzoli), a poruka je iz recnika trenutnog jezika.
    private void Proveri() {
        int danas = DateTime.Today.Year;
        bool sve = true;
        sve &= Oznaci(KartaPolje, Vazi(() => Validator.ProveriClanskuKartu(KartaPolje.Text)), "GreskaKarta");
        sve &= Oznaci(ImePolje, Popunjeno(ImePolje), "GreskaObavezno");
        sve &= Oznaci(PrezimePolje, Popunjeno(PrezimePolje), "GreskaObavezno");
        sve &= Oznaci(DatumPolje, DatumPolje.SelectedDate is DateTime datum
                                  && Vazi(() => Validator.ProveriDatumRodjenja(datum)), "GreskaDatumRodjenja");
        sve &= Oznaci(UlicaPolje, Popunjeno(UlicaPolje), "GreskaObavezno");
        sve &= Oznaci(BrojPolje, Popunjeno(BrojPolje), "GreskaObavezno");
        sve &= Oznaci(GradPolje, Popunjeno(GradPolje), "GreskaObavezno");
        sve &= Oznaci(DrzavaPolje, Popunjeno(DrzavaPolje), "GreskaObavezno");
        sve &= Oznaci(TelefonPolje, Vazi(() => Validator.ProveriTelefon(TelefonPolje.Text)), "GreskaTelefon");
        sve &= Oznaci(EmailPolje, Vazi(() => Validator.ProveriEmail(EmailPolje.Text)), "GreskaEmail");
        sve &= Oznaci(GodinaPolje, int.TryParse(GodinaPolje.Text.Trim(), out int godina)
                                   && godina >= 1900 && godina <= danas, "GreskaGodinaClanstva", danas);
        sve &= StatusPolje.SelectedItem != null;

        JeValidna = sve;
        ValidnostPromenjena?.Invoke();
    }

    private static bool Popunjeno(TextBox polje) => !string.IsNullOrWhiteSpace(polje.Text);

    private static bool Vazi(Action provera) {
        try {
            provera();
            return true;
        } catch (ValidacijaException) {
            return false;
        }
    }

    private bool Oznaci(Control polje, bool ispravno, string kljucPoruke, params object[] argumenti) {
        if (!ispravno && _dirana.Contains(polje)) {
            polje.BorderBrush = Brushes.Red;
            polje.ToolTip = Jezik.T(kljucPoruke, argumenti);
        } else {
            polje.ClearValue(BorderBrushProperty);
            polje.ClearValue(ToolTipProperty);
        }
        return ispravno;
    }
}
