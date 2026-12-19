using System.Windows;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class IzmenaPosetiocaDialog : Window {
    private readonly Posetilac _posetilac;

    public IzmenaPosetiocaDialog(Posetilac posetilac) {
        InitializeComponent();
        _posetilac = posetilac;

        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
        Forma.Popuni(posetilac);
        Title = $"Izmena posetioca: {posetilac.Ime} {posetilac.Prezime}";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            App.PosetilacController.Izmeni(_posetilac.Id, Forma.NapraviPosetioca(), Forma.NapraviAdresu());
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
