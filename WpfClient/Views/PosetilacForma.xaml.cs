using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core.Models;
using Core.Utils;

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

    private void Proveri() {
        bool sve = true;
        sve &= Oznaci(KartaPolje, () => Validator.ProveriClanskuKartu(KartaPolje.Text));
        sve &= Oznaci(ImePolje, () => Validator.Obavezno(ImePolje.Text, "Ime"));
        sve &= Oznaci(PrezimePolje, () => Validator.Obavezno(PrezimePolje.Text, "Prezime"));
        sve &= Oznaci(DatumPolje, ProveriDatum);
        sve &= Oznaci(UlicaPolje, () => Validator.Obavezno(UlicaPolje.Text, "Ulica"));
        sve &= Oznaci(BrojPolje, () => Validator.Obavezno(BrojPolje.Text, "Broj"));
        sve &= Oznaci(GradPolje, () => Validator.Obavezno(GradPolje.Text, "Grad"));
        sve &= Oznaci(DrzavaPolje, () => Validator.Obavezno(DrzavaPolje.Text, "Država"));
        sve &= Oznaci(TelefonPolje, () => Validator.ProveriTelefon(TelefonPolje.Text));
        sve &= Oznaci(EmailPolje, () => Validator.ProveriEmail(EmailPolje.Text));
        sve &= Oznaci(GodinaPolje, ProveriGodinu);
        sve &= StatusPolje.SelectedItem != null;

        JeValidna = sve;
        ValidnostPromenjena?.Invoke();
    }

    private void ProveriDatum() {
        if (DatumPolje.SelectedDate == null)
            throw new ValidacijaException("Izaberite datum rođenja.");
        Validator.ProveriDatumRodjenja(DatumPolje.SelectedDate.Value);
    }

    private void ProveriGodinu() {
        int danas = DateTime.Today.Year;
        if (!int.TryParse(GodinaPolje.Text.Trim(), out int godina) || godina < 1900 || godina > danas)
            throw new ValidacijaException($"Godina članstva mora biti broj između 1900 i {danas}.");
    }

    // Pokrene proveru iz Core.Utils.Validator; ako baci izuzetak, polje nije ispravno.
    private bool Oznaci(Control polje, Action provera) {
        string? greska = null;
        try {
            provera();
        } catch (ValidacijaException ex) {
            greska = ex.Message;
        }

        if (greska != null && _dirana.Contains(polje)) {
            polje.BorderBrush = Brushes.Red;
            polje.ToolTip = greska;
        } else {
            polje.ClearValue(BorderBrushProperty);
            polje.ClearValue(ToolTipProperty);
        }
        return greska == null;
    }
}
