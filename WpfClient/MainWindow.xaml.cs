using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace WpfClient;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();
    }

    private void Novi_Executed(object sender, ExecutedRoutedEventArgs e) {
        NijeJosUradjeno("Dodavanje");
    }

    private void Sacuvaj_Executed(object sender, ExecutedRoutedEventArgs e) {
        App.SacuvajSve();
        MessageBox.Show(this, "Podaci su sačuvani.", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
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
        NijeJosUradjeno("Prozor za izdavače");
    }

    private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e) {
        Close();
    }

    private void Izmeni_Executed(object sender, ExecutedRoutedEventArgs e) {
        NijeJosUradjeno("Izmena");
    }

    private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e) {
        NijeJosUradjeno("Brisanje");
    }

    private void OAplikaciji_Executed(object sender, ExecutedRoutedEventArgs e) {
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
        App.SacuvajSve();
    }

    private void NijeJosUradjeno(string sta) {
        MessageBox.Show(this, $"{sta} će biti urađeno u narednim koracima.", "Sajam knjiga",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
