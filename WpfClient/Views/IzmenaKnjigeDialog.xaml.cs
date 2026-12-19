using System.Windows;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class IzmenaKnjigeDialog : Window {
    private readonly Knjiga _knjiga;

    public IzmenaKnjigeDialog(Knjiga knjiga) {
        InitializeComponent();
        _knjiga = knjiga;

        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
        Forma.Popuni(knjiga);
        Title = Jezik.T("IzmenaKnjigeNaslov", knjiga.Naziv);
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            Knjiga izmene = Forma.NapraviKnjigu();
            izmene.Id = _knjiga.Id;
            App.KnjigaController.Izmeni(izmene);
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
