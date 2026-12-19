using System.ComponentModel;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views;

public partial class AutoriView : UserControl {
    public AutoriView() {
        InitializeComponent();

        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        Osvezi();
        App.AutorController.PodaciPromenjeni += Osvezi;
    }

    public Autor? IzabraniAutor => Tabela.SelectedItem as Autor;

    private void Osvezi() {
        Tabela.ItemsSource = App.AutorController.GetAll();
    }
}
