using System.Windows;
using Core.Models;

namespace WpfClient.Views;

public partial class AutorPosetiociWindow : Window {
    public AutorPosetiociWindow(Autor autor) {
        InitializeComponent();
        OpisTekst.Text = $"Posetioci koji na listi želja imaju bar jednu knjigu autora {autor.Ime} {autor.Prezime}:";
        Rezultat.Postavi(App.PosetilacController.PosetiociSaKnjigamaAutora(autor));
    }
}
