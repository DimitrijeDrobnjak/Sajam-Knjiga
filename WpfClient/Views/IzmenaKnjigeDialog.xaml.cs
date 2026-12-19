using System.Windows;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class IzmenaKnjigeDialog : Window {
    private readonly Knjiga _knjiga;

    public IzmenaKnjigeDialog(Knjiga knjiga) {
        InitializeComponent();
        _knjiga = knjiga;

        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
        Forma.Popuni(knjiga);
        Title = $"Izmena knjige: {knjiga.Naziv}";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            Knjiga izmene = Forma.NapraviKnjigu();
            izmene.Id = _knjiga.Id;
            App.KnjigaController.Izmeni(izmene);
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
