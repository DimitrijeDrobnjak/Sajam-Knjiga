using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

// Polja za unos knjige, isti princip kao PosetilacForma.
public partial class KnjigaForma : UserControl {
    private readonly HashSet<Control> _dirana = new HashSet<Control>();
    private readonly List<Izdavac> _izdavaci = new List<Izdavac>();

    public event Action? ValidnostPromenjena;

    public bool JeValidna { get; private set; }

    public KnjigaForma() {
        InitializeComponent();
        if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            return;

        _izdavaci.AddRange(App.IzdavacController.GetAll());
        IzdavacPolje.ItemsSource = _izdavaci;
    }

    public void Popuni(Knjiga k) {
        IsbnPolje.Text = k.Isbn;
        NazivPolje.Text = k.Naziv;
        ZanrPolje.Text = k.Zanr;
        GodinaPolje.Text = k.GodinaIzdanja.ToString();
        CenaPolje.Text = k.Cena.ToString(CultureInfo.CurrentCulture);
        BrojStranaPolje.Text = k.BrojStrana.ToString();
        IzdavacPolje.SelectedItem = _izdavaci.FirstOrDefault(i => i.Id == k.Izdavac?.Id);

        foreach (Control polje in new Control[] { IsbnPolje, NazivPolje, ZanrPolje, GodinaPolje,
                     CenaPolje, BrojStranaPolje, IzdavacPolje })
            _dirana.Add(polje);
        Proveri();
    }

    public Knjiga NapraviKnjigu() {
        return new Knjiga {
            Isbn = IsbnPolje.Text.Trim(),
            Naziv = NazivPolje.Text.Trim(),
            Zanr = ZanrPolje.Text.Trim(),
            GodinaIzdanja = int.Parse(GodinaPolje.Text.Trim()),
            Cena = ProcitajCenu()!.Value,
            BrojStrana = int.Parse(BrojStranaPolje.Text.Trim()),
            Izdavac = IzdavacPolje.SelectedItem as Izdavac
        };
    }

    private void Polje_Promenjeno(object sender, RoutedEventArgs e) {
        if (sender is Control polje)
            _dirana.Add(polje);
        Proveri();
    }

    private void Proveri() {
        bool sve = true;
        sve &= Oznaci(IsbnPolje, () => Validator.Obavezno(IsbnPolje.Text, "ISBN"));
        sve &= Oznaci(NazivPolje, () => Validator.Obavezno(NazivPolje.Text, "Naziv"));
        sve &= Oznaci(ZanrPolje, () => Validator.Obavezno(ZanrPolje.Text, "Žanr"));
        sve &= Oznaci(GodinaPolje, ProveriGodinu);
        sve &= Oznaci(CenaPolje, ProveriCenu);
        sve &= Oznaci(BrojStranaPolje, ProveriBrojStrana);
        sve &= Oznaci(IzdavacPolje, ProveriIzdavaca);

        JeValidna = sve;
        ValidnostPromenjena?.Invoke();
    }

    private void ProveriGodinu() {
        int danas = DateTime.Today.Year;
        if (!int.TryParse(GodinaPolje.Text.Trim(), out int godina) || godina < 1 || godina > danas)
            throw new ValidacijaException($"Godina izdanja mora biti broj između 1 i {danas}.");
    }

    // Prihvata i decimalni zarez i tacku (1200,50 i 1200.50).
    private double? ProcitajCenu() {
        string tekst = CenaPolje.Text.Trim().Replace(',', '.');
        if (double.TryParse(tekst, NumberStyles.Number, CultureInfo.InvariantCulture, out double cena))
            return cena;
        return null;
    }

    private void ProveriCenu() {
        double? cena = ProcitajCenu();
        if (cena == null || cena < 0)
            throw new ValidacijaException("Cena mora biti broj veći ili jednak nuli.");
    }

    private void ProveriBrojStrana() {
        if (!int.TryParse(BrojStranaPolje.Text.Trim(), out int strana) || strana <= 0)
            throw new ValidacijaException("Broj strana mora biti ceo broj veći od nule.");
    }

    private void ProveriIzdavaca() {
        if (IzdavacPolje.SelectedItem == null)
            throw new ValidacijaException("Izaberite izdavača.");
    }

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
