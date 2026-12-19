using System.Windows;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class DodavanjeKnjigeDialog : Window {
    public DodavanjeKnjigeDialog() {
        InitializeComponent();
        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            App.KnjigaController.Dodaj(Forma.NapraviKnjigu());
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
