using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class PoredjenjeKnjigaWindow : Window {
    public PoredjenjeKnjigaWindow() {
        InitializeComponent();

        List<Knjiga> knjige = App.KnjigaController.GetAll();
        PrvaKnjigaPolje.ItemsSource = knjige;
        DrugaKnjigaPolje.ItemsSource = knjige;

        // spec: u rezultatima br. karte, ime, prezime, status
        ObeNaListiRezultat.PrikaziAdresu = false;
        KupiliPrvuRezultat.PrikaziAdresu = false;
        Osvezi();
    }

    private void Knjiga_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        Osvezi();
    }

    private void Osvezi() {
        Knjiga? prva = PrvaKnjigaPolje.SelectedItem as Knjiga;
        Knjiga? druga = DrugaKnjigaPolje.SelectedItem as Knjiga;

        if (prva == null || druga == null) {
            Prikazi(Jezik.T("PoredjenjeIzaberite"), new List<Posetilac>(), new List<Posetilac>());
            return;
        }
        if (prva.Id == druga.Id) {
            Prikazi(Jezik.T("PoredjenjeRazlicite"), new List<Posetilac>(), new List<Posetilac>());
            return;
        }

        Prikazi(Jezik.T("PoredjenjeIzbor", prva.Naziv, prva.Isbn, druga.Naziv, druga.Isbn),
            App.PosetilacController.ImajuObeKnjigeNaListiZelja(prva, druga),
            App.PosetilacController.KupiliPrvuANisuDrugu(prva, druga));
    }

    private void Prikazi(string poruka, List<Posetilac> obeNaListi, List<Posetilac> kupiliPrvu) {
        PorukaTekst.Text = poruka;
        ObeNaListiRezultat.Postavi(obeNaListi);
        KupiliPrvuRezultat.Postavi(kupiliPrvu);
    }
}
