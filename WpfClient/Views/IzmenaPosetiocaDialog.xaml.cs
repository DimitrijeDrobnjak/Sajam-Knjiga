using System.Linq;
using System.Windows;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class IzmenaPosetiocaDialog : Window {
    private readonly Posetilac _posetilac;

    public IzmenaPosetiocaDialog(Posetilac posetilac) {
        InitializeComponent();
        _posetilac = posetilac;

        Forma.ValidnostPromenjena += () => PotvrdiDugme.IsEnabled = Forma.JeValidna;
        Forma.Popuni(posetilac);
        Title = Jezik.T("IzmenaPosetiocaNaslov", posetilac.Ime, posetilac.Prezime);
        OsveziListe();
    }

    private void OsveziListe() {
        KupljeneTabela.ItemsSource = _posetilac.Kupovine.ToList();
        ZeljeTabela.ItemsSource = _posetilac.ListaZelja.ToList();

        ProsecnaOcenaTekst.Text = _posetilac.ProsecnaOcena.ToString("0.00");
        double potrosnja = _posetilac.Kupovine.Sum(k => k.Knjiga?.Cena ?? 0);
        PotrosnjaTekst.Text = $"{potrosnja:N2} {Jezik.T("Valuta")}";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            App.PosetilacController.Izmeni(_posetilac.Id, Forma.NapraviPosetioca(), Forma.NapraviAdresu());
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void PonistiKupovinu_Click(object sender, RoutedEventArgs e) {
        if (KupljeneTabela.SelectedItem is not Kupovina kupovina) {
            MessageBox.Show(this, Jezik.T("PonistavanjeIzaberite"), Jezik.T("PonistavanjeNaslov"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string naziv = kupovina.Knjiga?.Naziv ?? Jezik.T("NepoznataKnjiga");
        if (!PotvrdaDialog.Pitaj(this, Jezik.T("PonistavanjeNaslov"),
                Jezik.T("PonistavanjePitanje", naziv) + "\n" + Jezik.T("PonistavanjeNapomena")))
            return;

        try {
            App.KupovinaController.Ponisti(kupovina.Id);
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        OsveziListe();
    }

    private void DodajNaListuZelja_Click(object sender, RoutedEventArgs e) {
        if (new DodavanjeNaListuZeljaDialog(_posetilac) { Owner = this }.ShowDialog() == true)
            OsveziListe();
    }
}
