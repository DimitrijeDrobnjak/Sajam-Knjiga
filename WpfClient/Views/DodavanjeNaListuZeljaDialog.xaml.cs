using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class DodavanjeNaListuZeljaDialog : Window {
    private readonly Posetilac _posetilac;

    public DodavanjeNaListuZeljaDialog(Posetilac posetilac) {
        InitializeComponent();
        _posetilac = posetilac;
        KnjigeLista.ItemsSource = App.PosetilacController.KnjigeZaListuZelja(posetilac);
    }

    private void KnjigeLista_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        DodajDugme.IsEnabled = KnjigeLista.SelectedItem != null;
    }

    private void KnjigeLista_MouseDoubleClick(object sender, MouseButtonEventArgs e) {
        if (KnjigeLista.SelectedItem != null)
            Dodaj();
    }

    private void Dodaj_Click(object sender, RoutedEventArgs e) {
        Dodaj();
    }

    private void Dodaj() {
        if (KnjigeLista.SelectedItem is not Knjiga knjiga)
            return;
        try {
            App.PosetilacController.DodajNaListuZelja(_posetilac, knjiga);
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
