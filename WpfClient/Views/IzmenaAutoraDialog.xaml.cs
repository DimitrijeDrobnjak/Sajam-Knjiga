using System.Windows;
using Core.Models;
using Core.Utils;

namespace WpfClient.Views;

public partial class IzmenaAutoraDialog : Window
{
    private readonly Autor _autor;

    public IzmenaAutoraDialog(Autor autor) {
        InitializeComponent();
        _autor = autor;

        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
        Forma.Popuni(autor);
        Title = $"Izmena autora: {autor.Ime} {autor.Prezime}";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try
        {
            App.AutorController.Izmeni(Forma.NapraviAutora());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}