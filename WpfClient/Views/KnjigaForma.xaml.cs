
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class KnjigaForma : UserControl
{
    private readonly HashSet<Control> _dirana = new HashSet<Control>();
    private int _id;

    public event Action? ValidnostPromenjena;

    public bool JeValidna { get; private set; }

    public KnjigaForma()
    {
        InitializeComponent();

        IzdavacPolje.ItemsSource = App.IzdavacController.GetAll();
    }

    public void Popuni(Knjiga knjiga)
    {
        _id = knjiga.Id;

        IsbnPolje.Text = knjiga.Isbn;
        NazivPolje.Text = knjiga.Naziv;
        ZanrPolje.Text = knjiga.Zanr;
        GodinaPolje.Text = knjiga.GodinaIzdanja.ToString();
        CenaPolje.Text = knjiga.Cena.ToString(CultureInfo.CurrentCulture);
        BrojStranaPolje.Text = knjiga.BrojStrana.ToString();
        IzdavacPolje.SelectedItem = knjiga.Izdavac;

        foreach (Control polje in new Control[] {
            IsbnPolje, NazivPolje, ZanrPolje, GodinaPolje,
            CenaPolje, BrojStranaPolje, IzdavacPolje
        })
            _dirana.Add(polje);

        Proveri();
    }

    public Knjiga NapraviKnjigu()
    {
        return new Knjiga
        {
            Id = _id,
            Isbn = IsbnPolje.Text.Trim(),
            Naziv = NazivPolje.Text.Trim(),
            Zanr = ZanrPolje.Text.Trim(),
            GodinaIzdanja = int.Parse(GodinaPolje.Text.Trim()),
            Cena = double.Parse(CenaPolje.Text.Trim(), CultureInfo.CurrentCulture),
            BrojStrana = int.Parse(BrojStranaPolje.Text.Trim()),
            Izdavac = IzdavacPolje.SelectedItem as Izdavac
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
        if (!int.TryParse(GodinaPolje.Text.Trim(), out int godina) ||
            godina < 1 || godina > DateTime.Now.Year)
            throw new ValidacijaException("Godina izdanja nije ispravna!");
    }

    private void ProveriCenu() {
        if (!double.TryParse(CenaPolje.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out double cena) ||
            !double.IsFinite(cena) || cena < 0)
            throw new ValidacijaException("Cena mora biti ispravan nenegativan broj.");
    }

    private void ProveriBrojStrana() {
        if (!int.TryParse(BrojStranaPolje.Text.Trim(), out int broj) || broj <= 0)
            throw new ValidacijaException("Broj strana mora biti pozitivan ceo broj.");
    }

    private void ProveriIzdavaca() {
        if (IzdavacPolje.SelectedItem is not Izdavac)
            throw new ValidacijaException("Izaberite izdavača.");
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

        if (greska != null && _dirana.Contains(polje))
        {
            polje.BorderBrush = Brushes.Red;
            polje.ToolTip = greska;
        }
        else
        {
            polje.ClearValue(BorderBrushProperty);
            polje.ClearValue(ToolTipProperty);
        }

        return greska == null;
    }
}
