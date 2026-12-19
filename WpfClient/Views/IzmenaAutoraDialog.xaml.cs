using System.Linq;
using System.Windows;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class IzmenaAutoraDialog : Window {
    private readonly Autor _autor;

    public IzmenaAutoraDialog(Autor autor) {
        InitializeComponent();
        _autor = autor;
        Title = Jezik.T("IzmenaAutoraNaslov", autor.Ime, autor.Prezime);

        InformacijeTekst.Text =
            $"{Jezik.T("AutorImePrezime")}: {autor.Ime} {autor.Prezime}\n" +
            $"{Jezik.T("AutorDatumRodjenja")}: {autor.DatumRodjenja:dd.MM.yyyy.}\n" +
            $"{Jezik.T("AutorAdresa")}: {autor.Adresa}\n" +
            $"{Jezik.T("AutorTelefon")}: {autor.Telefon}\n" +
            $"{Jezik.T("AutorEmail")}: {autor.Email}\n" +
            $"{Jezik.T("AutorBrojLicneKarte")}: {autor.BrojLicneKarte}\n" +
            $"{Jezik.T("AutorGodineIskustva")}: {autor.GodineIskustva}";

        OsveziKnjige();
    }

    private void OsveziKnjige() {
        KnjigeTabela.ItemsSource = _autor.Knjige.ToList();
    }

    private void DodajKnjigu_Click(object sender, RoutedEventArgs e) {
        if (new DodavanjeKnjigeAutoruDialog(_autor) { Owner = this }.ShowDialog() == true)
            OsveziKnjige();
    }

    private void UkloniKnjigu_Click(object sender, RoutedEventArgs e) {
        if (KnjigeTabela.SelectedItem is not Knjiga knjiga) {
            MessageBox.Show(this, Jezik.T("UklanjanjeKnjigeIzaberite"), Jezik.T("UklanjanjeKnjigeNaslov"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!PotvrdaDialog.Pitaj(this, Jezik.T("UklanjanjeKnjigeNaslov"),
                Jezik.T("UklanjanjeKnjigePitanje", knjiga.Naziv, _autor.Ime, _autor.Prezime)))
            return;

        try {
            App.AutorController.UkloniKnjigu(_autor, knjiga);
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        OsveziKnjige();
    }
}
