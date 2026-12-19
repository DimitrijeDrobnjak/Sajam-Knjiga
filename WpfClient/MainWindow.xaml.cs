using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Core.Utils;
using WpfClient.Lokalizacija;
using WpfClient.Views;

namespace WpfClient;

public partial class MainWindow : Window {
    private readonly DispatcherTimer _sat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

    public MainWindow() {
        InitializeComponent();

        _sat.Tick += (s, e) => OsveziDatumIVreme();
        OsveziDatumIVreme();
        _sat.Start();
        OsveziNazivTaba();

        Jezik.Promenjen += OsveziJezik;
        OsveziJezik();
    }

    // Tekstovi iz XAML-a ({DynamicResource}) se menjaju sami; ovde samo ono sto se postavlja iz koda.
    private void OsveziJezik() {
        OsveziNazivTaba();
        SrpskiStavka.IsChecked = Jezik.Trenutni == Jezik.Srpski;
        EngleskiStavka.IsChecked = Jezik.Trenutni == Jezik.Engleski;
    }

    private void JezikSrpski_Executed(object sender, ExecutedRoutedEventArgs e) {
        Jezik.Postavi(Jezik.Srpski);
    }

    private void JezikEngleski_Executed(object sender, ExecutedRoutedEventArgs e) {
        Jezik.Postavi(Jezik.Engleski);
    }

    private void OsveziDatumIVreme() {
        DateTime sada = DateTime.Now;
        TekstDatum.Text = sada.ToString("dd.MM.yyyy.");
        TekstVreme.Text = sada.ToString("HH:mm:ss");
    }

    private void OsveziNazivTaba() {
        // x:Name taba (TabPosetioci, TabAutori, TabKnjige) je ujedno i kljuc njegovog naziva u recniku.
        TekstTab.Text = Tabovi.SelectedItem is TabItem tab ? Jezik.T(tab.Name) : "";
    }

    // SelectionChanged stize i od tabela unutar tabova (kad se izabere red),
    // pa se reaguje samo kad se promeni bas tab.
    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        if (e.Source == Tabovi)
            OsveziNazivTaba();
    }

    private void Novi_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            new DodavanjePosetiocaDialog { Owner = this }.ShowDialog();
            return;
        }
        if (Tabovi.SelectedItem == TabKnjige) {
            new DodavanjeKnjigeDialog { Owner = this }.ShowDialog();
            return;
        }
        NijeJosUradjeno();
    }

    private void Sacuvaj_Executed(object sender, ExecutedRoutedEventArgs e) {
        App.SacuvajSve();
        MessageBox.Show(this, Jezik.T("PorukaSacuvano"), Jezik.T("AppNaziv"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OtvoriPosetioce_Executed(object sender, ExecutedRoutedEventArgs e) {
        Tabovi.SelectedItem = TabPosetioci;
    }

    private void OtvoriKnjige_Executed(object sender, ExecutedRoutedEventArgs e) {
        Tabovi.SelectedItem = TabKnjige;
    }

    private void OtvoriAutore_Executed(object sender, ExecutedRoutedEventArgs e) {
        Tabovi.SelectedItem = TabAutori;
    }

    private void OtvoriIzdavace_Executed(object sender, ExecutedRoutedEventArgs e) {
        new IzdavaciWindow { Owner = this }.ShowDialog();
    }

    private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e) {
        Close();
    }

    private void Izmeni_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            if (PosetiociPrikaz.IzabraniPosetilac is not { } posetilac) {
                IzaberiteRed("KogaPosetioca");
                return;
            }
            new IzmenaPosetiocaDialog(posetilac) { Owner = this }.ShowDialog();
            return;
        }
        if (Tabovi.SelectedItem == TabKnjige) {
            if (KnjigePrikaz.IzabranaKnjiga is not { } knjiga) {
                IzaberiteRed("KogaKnjigu");
                return;
            }
            new IzmenaKnjigeDialog(knjiga) { Owner = this }.ShowDialog();
            return;
        }
        if (Tabovi.SelectedItem == TabAutori) {
            if (AutoriPrikaz.IzabraniAutor is not { } autor) {
                IzaberiteRed("KogaAutora");
                return;
            }
            new IzmenaAutoraDialog(autor) { Owner = this }.ShowDialog();
            return;
        }
        NijeJosUradjeno();
    }

    private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            ObrisiPosetioca();
            return;
        }
        NijeJosUradjeno();
    }

    private void ObrisiPosetioca() {
        if (PosetiociPrikaz.IzabraniPosetilac is not { } posetilac) {
            IzaberiteRed("KogaPosetioca");
            return;
        }

        string poruka = Jezik.T("BrisanjePosetiocaPitanje", posetilac.Ime, posetilac.Prezime, posetilac.BrojClanskeKarte)
                        + "\n\n" + Jezik.T("BrisanjePosetiocaNapomena");
        MessageBoxResult odgovor = MessageBox.Show(this, poruka, Jezik.T("BrisanjePosetiocaNaslov"),
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        if (odgovor != MessageBoxResult.Yes)
            return;

        try {
            App.PosetilacController.Obrisi(posetilac.Id);
        } catch (ValidacijaException ex) {
            MessageBox.Show(this, Poruke.Prevedi(ex), Jezik.T("NaslovGreska"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void PosetiociAutora_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (AutoriPrikaz.IzabraniAutor is not { } autor) {
            Tabovi.SelectedItem = TabAutori;
            IzaberiteRed("KogaAutora");
            return;
        }
        new AutorPosetiociWindow(autor) { Owner = this }.ShowDialog();
    }

    private void PoredjenjeKnjiga_Executed(object sender, ExecutedRoutedEventArgs e) {
        new PoredjenjeKnjigaWindow { Owner = this }.ShowDialog();
    }

    private void OAplikaciji_Executed(object sender, ExecutedRoutedEventArgs e) {
        string tekst =
            Jezik.T("AboutVerzija") + "\n\n" +
            Jezik.T("AboutOpis") + "\n\n" +
            Jezik.T("AboutAutori") + "\n\n" +
            "Dimitrije Drobnjak (RA119/2024)\n" +
            Jezik.T("AboutStudent") + "\n\n" +
            "Bogdan Ilijev (RA186/2024)\n" +
            Jezik.T("AboutStudent");
        MessageBox.Show(this, tekst, Jezik.T("AboutNaslov"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Window_Closing(object? sender, CancelEventArgs e) {
        _sat.Stop();
        App.SacuvajSve();
    }

    private void IzaberiteRed(string kogaKljuc) {
        MessageBox.Show(this, Jezik.T("PorukaIzaberiteRed", Jezik.T(kogaKljuc)), Jezik.T("AppNaziv"),
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void NijeJosUradjeno() {
        MessageBox.Show(this, Jezik.T("PorukaNijeUradjeno"), Jezik.T("AppNaziv"),
            MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
