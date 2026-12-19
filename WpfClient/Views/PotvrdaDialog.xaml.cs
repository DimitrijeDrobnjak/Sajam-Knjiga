using System.Windows;

namespace WpfClient.Views;

// Modalni dijalog sa porukom i dugmadima Potvrdi / Odustani, centriran na prozor koji ga otvara.
public partial class PotvrdaDialog : Window {
    public PotvrdaDialog(string naslov, string poruka) {
        InitializeComponent();
        Title = naslov;
        PorukaTekst.Text = poruka;
    }

    public static bool Pitaj(Window vlasnik, string naslov, string poruka) {
        return new PotvrdaDialog(naslov, poruka) { Owner = vlasnik }.ShowDialog() == true;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) {
        DialogResult = true;
    }
}
