using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

// Prozor za upravljanje izdavacima (File > Open > Izdavaci).
// Levo su svi izdavaci, desno autori koji su izdavali kod izabranog izdavaca.
public partial class IzdavaciWindow : Window {
    public IzdavaciWindow() {
        InitializeComponent();
        OsveziIzdavace();
        if (IzdavaciTabela.Items.Count > 0)
            IzdavaciTabela.SelectedIndex = 0;
    }

    private Izdavac? IzabraniIzdavac => IzdavaciTabela.SelectedItem as Izdavac;

    private void OsveziIzdavace() {
        int? izabran = IzabraniIzdavac?.Id;
        IzdavaciTabela.ItemsSource = App.IzdavacController.GetAll();
        if (izabran != null)
            IzdavaciTabela.SelectedItem = IzdavaciTabela.Items.Cast<Izdavac>().FirstOrDefault(i => i.Id == izabran);
    }

    private void OsveziAutore() {
        Izdavac? izdavac = IzabraniIzdavac;
        AutoriTabela.ItemsSource = izdavac == null ? null : App.IzdavacController.AutoriKojiSuIzdavali(izdavac);
        TrenutniSefTekst.Text = izdavac?.Sef == null
            ? Jezik.T("TrenutniSefNema")
            : Jezik.T("TrenutniSef", izdavac.Sef.Ime, izdavac.Sef.Prezime, izdavac.Sef.GodineIskustva);
        PostaviDugme.IsEnabled = false;
    }

    private void IzdavaciTabela_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        OsveziAutore();
    }

    private void AutoriTabela_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        PostaviDugme.IsEnabled = AutoriTabela.SelectedItem != null;
    }

    private void PostaviSefa_Click(object sender, RoutedEventArgs e) {
        if (IzabraniIzdavac is not { } izdavac || AutoriTabela.SelectedItem is not Autor autor)
            return;

        try {
            App.IzdavacController.PostaviSefa(izdavac, autor);
            OsveziIzdavace();
            MessageBox.Show(this, Jezik.T("SefPostavljen", autor.Ime, autor.Prezime, izdavac.Naziv),
                Jezik.T("SefPostavljenNaslov"), MessageBoxButton.OK, MessageBoxImage.Information);
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
