using System.Windows;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class DodavanjePosetiocaDialog : Window {
    public DodavanjePosetiocaDialog() {
        InitializeComponent();
        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            App.PosetilacController.Dodaj(Forma.NapraviPosetioca(), Forma.NapraviAdresu());
            DialogResult = true;
        } catch (ValidacijaException ex) {
            // npr. broj clanske karte vec postoji: to zna samo servis
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
