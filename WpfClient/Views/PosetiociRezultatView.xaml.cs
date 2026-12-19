using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;
using WpfClient.Controllers;

namespace WpfClient.Views;

public partial class PosetiociRezultatView : UserControl {
    private List<Posetilac> _svi = new List<Posetilac>();

    public PosetiociRezultatView() {
        InitializeComponent();
    }

    public bool PrikaziAdresu {
        set => Tabela.Columns.Last().Visibility = value ? Visibility.Visible : Visibility.Collapsed;
    }

    public void Postavi(IEnumerable<Posetilac> posetioci) {
        _svi = posetioci.ToList();
        PretragaPolje.Text = "";
        Prikazi(_svi);
    }

    private void Prikazi(List<Posetilac> posetioci) {
        Tabela.ItemsSource = posetioci;
        BrojTekst.Text = Jezik.T("UkupnoTekst", posetioci.Count);
    }

    private void Pretrazi() {
        try {
            Prikazi(PosetilacController.Filtriraj(_svi, PretragaPolje.Text));
        } catch (ValidacijaException ex) {
            MessageBox.Show(Window.GetWindow(this), Poruke.Prevedi(ex), Jezik.T("NaslovPretraga"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e) {
        Pretrazi();
    }

    private void PretragaPolje_KeyDown(object sender, KeyEventArgs e) {
        if (e.Key == Key.Enter)
            Pretrazi();
    }
}
