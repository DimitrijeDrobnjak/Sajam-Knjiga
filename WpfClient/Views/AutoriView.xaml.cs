using System.Linq;
using System.ComponentModel;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views;

public partial class AutoriView : UserControl
{
    public AutoriView()
    {
        InitializeComponent();

        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        Osvezi();

        App.AutorController.PodaciPromenjeni += Osvezi;
    }

    public Autor? IzabraniAutor => Tabela.SelectedItem as Autor;

    private void Osvezi()
    {
        Tabela.ItemsSource = App.AutorController.GetAll();
    }

    public void Pretrazi(string kriterijum)
    {
        var autori = App.AutorController.GetAll();

        if (string.IsNullOrWhiteSpace(kriterijum))
        {
            Tabela.ItemsSource = autori;
            return;
        }

        kriterijum = kriterijum.Trim().ToLower();

        Tabela.ItemsSource = autori.Where(a =>
            a.Ime.ToLower().Contains(kriterijum) ||
            a.Prezime.ToLower().Contains(kriterijum) ||
            a.Email.ToLower().Contains(kriterijum) ||
            a.BrojLicneKarte.ToLower().Contains(kriterijum)
        ).ToList();
    }
}
