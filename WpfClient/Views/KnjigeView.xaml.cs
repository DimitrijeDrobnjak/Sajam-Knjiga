
using System.ComponentModel;
using System.Windows.Controls;
using System.Linq;
using Core.Models;

namespace WpfClient.Views;

public partial class KnjigeView : UserControl
{
    public KnjigeView()
    {
        InitializeComponent();

        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        Osvezi();

        App.KnjigaController.PodaciPromenjeni += Osvezi;
    }

    public Knjiga? IzabranaKnjiga => Tabela.SelectedItem as Knjiga;

    private void Osvezi()
    {
        Tabela.ItemsSource = App.KnjigaController.GetAll();
    }

    public void Pretrazi(string kriterijum)
    {
        var knjige = App.KnjigaController.GetAll();

        if (string.IsNullOrWhiteSpace(kriterijum))
        {
            Tabela.ItemsSource = knjige;
            return;
        }

        kriterijum = kriterijum.Trim().ToLower();

        Tabela.ItemsSource = knjige.Where(k =>
            k.Isbn.ToLower().Contains(kriterijum) ||
            k.Naziv.ToLower().Contains(kriterijum) ||
            k.Zanr.ToLower().Contains(kriterijum)
        ).ToList();
    }
}
