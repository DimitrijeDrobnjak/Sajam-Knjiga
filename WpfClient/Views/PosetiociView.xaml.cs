using System.ComponentModel;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views;

// Sadrzaj taba Posetioci: tabela sa svim posetiocima.
public partial class PosetiociView : UserControl {
    public PosetiociView() {
        InitializeComponent();

        // U dizajneru Visual Studio-a aplikacija nije pokrenuta, pa kontroler ne postoji.
        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        Osvezi();
        App.PosetilacController.PodaciPromenjeni += Osvezi;
    }

    public Posetilac? IzabraniPosetilac => Tabela.SelectedItem as Posetilac;

    private void Osvezi() {
        Tabela.ItemsSource = App.PosetilacController.GetAll();
    }

    public void Pretrazi(string kriterijum) {
        var posetioci = App.PosetilacController.GetAll();

        if (string.IsNullOrWhiteSpace(kriterijum)) {
            Tabela.ItemsSource = posetioci;
            return;
        }

        kriterijum = kriterijum.Trim().ToLower();

        Tabela.ItemsSource = posetioci.Where(p =>
            (p.Ime ?? "").ToLower().Contains(kriterijum) ||
            (p.Prezime ?? "").ToLower().Contains(kriterijum) ||
            (p.BrojClanskeKarte ?? "").ToLower().Contains(kriterijum)
        ).ToList();
    }
}
