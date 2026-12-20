
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Core.Utils;
using WpfClient.Views;

namespace WpfClient;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _sat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

    public MainWindow()
    {
        InitializeComponent();

        _sat.Tick += (s, e) => OsveziDatumIVreme();
        OsveziDatumIVreme();
        _sat.Start();
        OsveziNazivTaba();
    }

    private void OsveziDatumIVreme()
    {
        DateTime sada = DateTime.Now;
        TekstDatum.Text = sada.ToString("dd.MM.yyyy.");
        TekstVreme.Text = sada.ToString("HH:mm:ss");
    }

    private void OsveziNazivTaba()
    {
        TekstTab.Text = (Tabovi.SelectedItem as TabItem)?.Header?.ToString() ?? "";
    }

    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source == Tabovi)
            OsveziNazivTaba();
    }

    private void Novi_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            new DodavanjePosetiocaDialog { Owner = this }.ShowDialog();
            return;
        }

        if (Tabovi.SelectedItem == TabAutori) {
            new DodavanjeAutoraDialog { Owner = this }.ShowDialog();
            return;
        }

        if (Tabovi.SelectedItem == TabKnjige)
        {
            new DodavanjeKnjigeDialog { Owner = this }.ShowDialog();
            return;
        }

        NijeJosUradjeno("Dodavanje");
    }

    private void Sacuvaj_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        App.SacuvajSve();
        MessageBox.Show(this, "Podaci su sačuvani.", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OtvoriPosetioce_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Tabovi.SelectedItem = TabPosetioci;
    }

    private void OtvoriKnjige_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Tabovi.SelectedItem = TabKnjige;
    }

    private void OtvoriAutore_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Tabovi.SelectedItem = TabAutori;
    }

    private void OtvoriIzdavace_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        NijeJosUradjeno("Prozor za izdavače");
    }

    private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Close();
    }

    private void Izmeni_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            if (PosetiociPrikaz.IzabraniPosetilac is not { } posetilac) {
                IzaberiteRed("posetioca");
                return;
            }

            new IzmenaPosetiocaDialog(posetilac) { Owner = this }.ShowDialog();
            return;
        }

        if (Tabovi.SelectedItem == TabAutori) {
            if (AutoriPrikaz.IzabraniAutor is not { } autor) {
                IzaberiteRed("autora");
                return;
            }

            new IzmenaAutoraDialog(autor) { Owner = this }.ShowDialog();
            return;
        }

        if (Tabovi.SelectedItem == TabKnjige) {
            if (KnjigePrikaz.IzabranaKnjiga is not { } knjiga)
            {
                IzaberiteRed("knjigu");
                return;
            }

            new IzmenaKnjigeDialog(knjiga) { Owner = this }.ShowDialog();
            return;
        }

        NijeJosUradjeno("Izmena");
    }

    private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            ObrisiPosetioca();
            return;
        }

        if (Tabovi.SelectedItem == TabAutori) {
            ObrisiAutora();
            return;
        }

        if (Tabovi.SelectedItem == TabKnjige) {
            ObrisiKnjigu();
            return;
        }

        NijeJosUradjeno("Brisanje");
    }

    private void ObrisiPosetioca() {
        if (PosetiociPrikaz.IzabraniPosetilac is not { } posetilac) {
            IzaberiteRed("posetioca");
            return;
        }

        MessageBoxResult odgovor = MessageBox.Show(this,
            $"Da li ste sigurni da želite da obrišete posetioca {posetilac.Ime} {posetilac.Prezime} " +
            $"({posetilac.BrojClanskeKarte})?\n\nObrisaće se i sve njegove kupovine.",
            "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

        if (odgovor != MessageBoxResult.Yes)
            return;

        try
        {
            App.PosetilacController.Obrisi(posetilac.Id);
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ObrisiAutora() {
        if (AutoriPrikaz.IzabraniAutor is not { } autor) {
            IzaberiteRed("autora");
            return;
        }

        MessageBoxResult odgovor = MessageBox.Show(this,
            $"Da li ste sigurni da želite da obrišete autora {autor.Ime} {autor.Prezime}?",
            "Brisanje autora", MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No);

        if (odgovor != MessageBoxResult.Yes)
            return;

        try
        {
            App.AutorController.Obrisi(autor.Id);
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OAplikaciji_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        string tekst =
            "Sajam knjiga, verzija 1.0\n\n" +
            "Desktop aplikacija namenjena referentu uprave sajma knjiga. " +
            "Omogućava evidenciju posetilaca, autora, knjiga, izdavača i kupovina, " +
            "kao i vođenje liste želja posetilaca.\n\n" +
            "Autori:\n\n" +
            "Dimitrije Drobnjak (RA119/2024)\n" +
            "Student računarstva i automatike na Fakultetu tehničkih nauka u Novom Sadu.\n\n" +
            "Bogdan Ilijev (RA186/2024)\n" +
            "Student računarstva i automatike na Fakultetu tehničkih nauka u Novom Sadu.";

        MessageBox.Show(this, tekst, "About", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Window_Closing(object? sender, CancelEventArgs e) {
        _sat.Stop();
        App.SacuvajSve();
    }

    private void IzaberiteRed(string koga) {
        MessageBox.Show(this, $"Najpre izaberite {koga} u tabeli.", "Sajam knjiga",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void NijeJosUradjeno(string sta) {
        MessageBox.Show(this, $"{sta} će biti urađeno u narednim koracima.", "Sajam knjiga",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Pretrazi_Executed(object sender, ExecutedRoutedEventArgs e) {
        if (Tabovi.SelectedItem == TabPosetioci) {
            PosetiociPrikaz.Pretrazi(PoljePretrage.Text);
            return;
        }

        if (Tabovi.SelectedItem == TabAutori) {
            AutoriPrikaz.Pretrazi(PoljePretrage.Text);
            return;
        }

        if (Tabovi.SelectedItem == TabKnjige) {
            KnjigePrikaz.Pretrazi(PoljePretrage.Text);
            return;
        }

        NijeJosUradjeno("Pretraga za ovaj tab");
    }

    private void PoljePretrage_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            Pretrazi_Executed(sender, null!);
    }

    private void ObrisiKnjigu() {
        if (KnjigePrikaz.IzabranaKnjiga is not { } knjiga) {
            IzaberiteRed("knjigu");
            return;
        }

        MessageBoxResult odgovor = MessageBox.Show(this,
            $"Da li ste sigurni da želite da obrišete knjigu \"{knjiga.Naziv}\" (ISBN: {knjiga.Isbn})?",
            "Brisanje knjige", MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No);

        if (odgovor != MessageBoxResult.Yes)
            return;

        try
        {
            App.KnjigaController.Obrisi(knjiga.Id);
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
