using System.Windows;
using Core.Utils;

namespace WpfClient.Views;

public partial class DodavanjeAutoraDialog : Window
{
    public DodavanjeAutoraDialog() {
        InitializeComponent();
        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try
        {
            App.AutorController.Dodaj(Forma.NapraviAutora());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}