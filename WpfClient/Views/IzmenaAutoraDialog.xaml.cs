using System.Linq;
using System.Windows;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class IzmenaAutoraDialog : Window {
    private readonly Autor _autor;

    public IzmenaAutoraDialog(Autor autor) {
        InitializeComponent();
        _autor = autor;
        Title = $"Izmena autora: {autor.Ime} {autor.Prezime}";

        InformacijeTekst.Text =
            $"Ime i prezime: {autor.Ime} {autor.Prezime}\n" +
            $"Datum rođenja: {autor.DatumRodjenja:dd.MM.yyyy.}\n" +
            $"Adresa: {autor.Adresa}\n" +
            $"Telefon: {autor.Telefon}\n" +
            $"E-mail: {autor.Email}\n" +
            $"Broj lične karte: {autor.BrojLicneKarte}\n" +
            $"Godine iskustva: {autor.GodineIskustva}";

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
            MessageBox.Show(this, "Najpre izaberite knjigu u tabeli.", "Uklanjanje knjige",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!PotvrdaDialog.Pitaj(this, "Uklanjanje knjige",
                $"Da li ste sigurni da želite da uklonite knjigu \"{knjiga.Naziv}\" " +
                $"iz spiska knjiga autora {_autor.Ime} {_autor.Prezime}?"))
            return;

        try {
            App.AutorController.UkloniKnjigu(_autor, knjiga);
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        OsveziKnjige();
    }
}
