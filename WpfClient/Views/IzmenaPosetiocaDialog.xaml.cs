using System.Linq;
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
        OsveziListe();
    }

    private void OsveziListe() {
        KupljeneTabela.ItemsSource = _posetilac.Kupovine.ToList();
        ZeljeTabela.ItemsSource = _posetilac.ListaZelja.ToList();

        ProsecnaOcenaTekst.Text = _posetilac.ProsecnaOcena.ToString("0.00");
        double potrosnja = _posetilac.Kupovine.Sum(k => k.Knjiga?.Cena ?? 0);
        PotrosnjaTekst.Text = $"{potrosnja:N2} din";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        try {
            App.PosetilacController.Izmeni(_posetilac.Id, Forma.NapraviPosetioca(), Forma.NapraviAdresu());
            DialogResult = true;
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void PonistiKupovinu_Click(object sender, RoutedEventArgs e) {
        if (KupljeneTabela.SelectedItem is not Kupovina kupovina) {
            MessageBox.Show(this, "Najpre izaberite knjigu u tabeli kupljenih.", "Poništavanje kupovine",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string naziv = kupovina.Knjiga?.Naziv ?? "(nepoznata knjiga)";
        if (!PotvrdaDialog.Pitaj(this, "Poništavanje kupovine",
                $"Da li ste sigurni da želite da poništite kupovinu knjige \"{naziv}\"?\n" +
                "Knjiga će biti vraćena na listu želja."))
            return;

        try {
            App.KupovinaController.Ponisti(kupovina.Id);
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        OsveziListe();
    }

    private void DodajNaListuZelja_Click(object sender, RoutedEventArgs e) {
        if (new DodavanjeNaListuZeljaDialog(_posetilac) { Owner = this }.ShowDialog() == true)
            OsveziListe();
    }
}
