using System.ComponentModel;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views;

public partial class KnjigeView : UserControl {
    public KnjigeView() {
        InitializeComponent();

        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        Osvezi();
        App.KnjigaController.PodaciPromenjeni += Osvezi;
    }

    public Knjiga? IzabranaKnjiga => Tabela.SelectedItem as Knjiga;

    private void Osvezi() {
        Tabela.ItemsSource = App.KnjigaController.GetAll();
    }
}
