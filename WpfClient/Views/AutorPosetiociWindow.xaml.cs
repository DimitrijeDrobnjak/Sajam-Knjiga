using System.Windows;
using Core.Models;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

public partial class AutorPosetiociWindow : Window {
    public AutorPosetiociWindow(Autor autor) {
        InitializeComponent();
        OpisTekst.Text = Jezik.T("AutorPosetiociOpis", autor.Ime, autor.Prezime);
        Rezultat.Postavi(App.PosetilacController.PosetiociSaKnjigamaAutora(autor));
    }
}
