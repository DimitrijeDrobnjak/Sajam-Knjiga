using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class AutorForma : UserControl
{
    private readonly HashSet<Control> _dirana = new HashSet<Control>();
    private int _id;

    public event Action? ValidnostPromenjena;

    public bool JeValidna { get; private set; }

    public AutorForma()
    {
        InitializeComponent();
    }

    public void Popuni(Autor autor)
    {
        _id = autor.Id;

        ImePolje.Text = autor.Ime;
        PrezimePolje.Text = autor.Prezime;
        DatumPolje.SelectedDate = autor.DatumRodjenja;
        UlicaPolje.Text = autor.Adresa?.Ulica ?? "";
        BrojPolje.Text = autor.Adresa?.Broj ?? "";
        GradPolje.Text = autor.Adresa?.Grad ?? "";
        DrzavaPolje.Text = autor.Adresa?.Drzava ?? "";
        TelefonPolje.Text = autor.Telefon;
        EmailPolje.Text = autor.Email;
        BrojLicneKartePolje.Text = autor.BrojLicneKarte;
        GodineIskustvaPolje.Text = autor.GodineIskustva.ToString();

        foreach (Control polje in new Control[] {
            ImePolje, PrezimePolje, DatumPolje, UlicaPolje, BrojPolje,
            GradPolje, DrzavaPolje, TelefonPolje, EmailPolje,
            BrojLicneKartePolje, GodineIskustvaPolje
        })
            _dirana.Add(polje);

        Proveri();
    }

    public Autor NapraviAutora()
    {
        return new Autor
        {
            Id = _id,
            Ime = ImePolje.Text.Trim(),
            Prezime = PrezimePolje.Text.Trim(),
            DatumRodjenja = DatumPolje.SelectedDate!.Value,
            Adresa = new Adresa
            {
                Ulica = UlicaPolje.Text.Trim(),
                Broj = BrojPolje.Text.Trim(),
                Grad = GradPolje.Text.Trim(),
                Drzava = DrzavaPolje.Text.Trim()
            },
            Telefon = TelefonPolje.Text.Trim(),
            Email = EmailPolje.Text.Trim(),
            BrojLicneKarte = BrojLicneKartePolje.Text.Trim(),
            GodineIskustva = int.Parse(GodineIskustvaPolje.Text.Trim())
        };
    }

    private void Polje_Promenjeno(object sender, RoutedEventArgs e)
    {
        if (sender is Control polje)
            _dirana.Add(polje);

        Proveri();
    }

    private void Proveri()
    {
        bool sve = true;

        sve &= Oznaci(ImePolje, () => Validator.Obavezno(ImePolje.Text, "Ime"));
        sve &= Oznaci(PrezimePolje, () => Validator.Obavezno(PrezimePolje.Text, "Prezime"));
        sve &= Oznaci(DatumPolje, ProveriDatum);
        sve &= Oznaci(UlicaPolje, () => Validator.Obavezno(UlicaPolje.Text, "Ulica"));
        sve &= Oznaci(BrojPolje, () => Validator.Obavezno(BrojPolje.Text, "Broj"));
        sve &= Oznaci(GradPolje, () => Validator.Obavezno(GradPolje.Text, "Grad"));
        sve &= Oznaci(DrzavaPolje, () => Validator.Obavezno(DrzavaPolje.Text, "Država"));
        sve &= Oznaci(TelefonPolje, () => Validator.ProveriTelefon(TelefonPolje.Text));
        sve &= Oznaci(EmailPolje, () => Validator.ProveriEmail(EmailPolje.Text));
        sve &= Oznaci(BrojLicneKartePolje, () => Validator.Obavezno(BrojLicneKartePolje.Text, "Broj lične karte"));
        sve &= Oznaci(GodineIskustvaPolje, ProveriGodineIskustva);

        JeValidna = sve;
        ValidnostPromenjena?.Invoke();
    }

    private void ProveriDatum()
    {
        if (DatumPolje.SelectedDate == null)
            throw new ValidacijaException("Izaberite datum rođenja.");

        Validator.ProveriDatumRodjenja(DatumPolje.SelectedDate.Value);
    }

    private void ProveriGodineIskustva()
    {
        if (!int.TryParse(GodineIskustvaPolje.Text.Trim(), out int godine) || godine < 0)
            throw new ValidacijaException("Godine iskustva moraju biti nenegativan ceo broj.");
    }

    private bool Oznaci(Control polje, Action provera)
    {
        string? greska = null;

        try
        {
            provera();
        }
        catch (ValidacijaException ex)
        {
            greska = ex.Message;
        }

        if (greska != null && _dirana.Contains(polje)) {
            polje.BorderBrush = Brushes.Red;
            polje.ToolTip = greska;
        }
        else {
            polje.ClearValue(BorderBrushProperty);
            polje.ClearValue(ToolTipProperty);
        }

        return greska == null;
    }
}