using System.Windows;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class IzmenaKnjigeDialog : Window
{
    public IzmenaKnjigeDialog(Knjiga knjiga)
    {
        InitializeComponent();

        Forma.ValidnostPromenjena += () =>
            PotvrdiDugme.IsEnabled = Forma.JeValidna;

        Forma.Popuni(knjiga);
        Title = $"Izmena knjige: {knjiga.Naziv}";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            App.KnjigaController.Izmeni(Forma.NapraviKnjigu());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}