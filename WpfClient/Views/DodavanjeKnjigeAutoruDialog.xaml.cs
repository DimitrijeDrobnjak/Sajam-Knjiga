using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class DodavanjeKnjigeAutoruDialog : Window {
    private readonly Autor _autor;

    public DodavanjeKnjigeAutoruDialog(Autor autor) {
        InitializeComponent();
        _autor = autor;
        Title = Jezik.T("DodajKnjiguAutoruNaslov", autor.Ime, autor.Prezime);
        KnjigeLista.ItemsSource = App.AutorController.KnjigeKojeAutorNema(autor);
    }

    private void KnjigeLista_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        PotvrdiDugme.IsEnabled = KnjigeLista.SelectedItems.Count > 0;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            foreach (Knjiga knjiga in KnjigeLista.SelectedItems.Cast<Knjiga>().ToList())
                App.AutorController.DodajKnjigu(_autor, knjiga);
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
