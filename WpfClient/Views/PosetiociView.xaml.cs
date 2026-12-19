using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Core.Models;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Views;

// Tab Posetioci. Prikaz uvek ide istim redom: pretraga -> sortiranje -> paginacija,
// pa se ove tri stvari medjusobno ne kvare.
public partial class PosetiociView : UserControl {
    private const int PoStrani = 16;

    private string _upit = "";
    private List<Posetilac> _rezultat = new List<Posetilac>();
    private DataGridColumn? _sortKolona;
    private bool _rastuce = true;
    private int _strana;

    public PosetiociView() {
        InitializeComponent();

        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        Osvezi();
        App.PosetilacController.PodaciPromenjeni += Osvezi;
        App.KupovinaController.PodaciPromenjeni += Osvezi;
        Jezik.Promenjen += Prikazi;
    }

    public Posetilac? IzabraniPosetilac => Tabela.SelectedItem as Posetilac;

    // Podaci su se promenili (dodavanje, izmena, brisanje): ista pretraga, isto sortiranje, ista strana.
    private void Osvezi() {
        _rezultat = App.PosetilacController.Pretrazi(_upit);
        Prikazi();
    }

    private void Prikazi() {
        IEnumerable<Posetilac> lista = _rezultat;
        if (_sortKolona != null) {
            Comparer<Posetilac> poredjenje = Comparer<Posetilac>.Create(Uporedi(_sortKolona.SortMemberPath));
            lista = _rastuce ? lista.OrderBy(p => p, poredjenje) : lista.OrderByDescending(p => p, poredjenje);
        }

        int brojStrana = Math.Max(1, (int)Math.Ceiling(_rezultat.Count / (double)PoStrani));
        _strana = Math.Clamp(_strana, 0, brojStrana - 1);

        Tabela.ItemsSource = lista.Skip(_strana * PoStrani).Take(PoStrani).ToList();

        // Nova ItemsSource brise strelicu u zaglavlju, pa se vraca rucno.
        if (_sortKolona != null)
            _sortKolona.SortDirection = _rastuce ? ListSortDirection.Ascending : ListSortDirection.Descending;

        StranaTekst.Text = Jezik.T("StranaTekst", _strana + 1, brojStrana, _rezultat.Count);
        PrethodnaDugme.IsEnabled = _strana > 0;
        SledecaDugme.IsEnabled = _strana < brojStrana - 1;
    }

    private static Comparison<Posetilac> Uporedi(string kolona) {
        return kolona switch {
            "BrojClanskeKarte" => (a, b) => UporediKarte(a.BrojClanskeKarte, b.BrojClanskeKarte),
            "Ime" => (a, b) => string.Compare(a.Ime, b.Ime, StringComparison.CurrentCultureIgnoreCase),
            "Prezime" => (a, b) => string.Compare(a.Prezime, b.Prezime, StringComparison.CurrentCultureIgnoreCase),
            "GodinaClanstva" => (a, b) => a.GodinaClanstva.CompareTo(b.GodinaClanstva),
            "Status" => (a, b) => a.Status.CompareTo(b.Status),
            "ProsecnaOcena" => (a, b) => a.ProsecnaOcena.CompareTo(b.ProsecnaOcena),
            _ => (a, b) => 0
        };
    }

    // CK-2-2025 treba da bude pre CK-10-2019: delovi koji su brojevi porede se kao brojevi,
    // a ne kao tekst (leksikografski bi "10" bilo pre "2").
    private static int UporediKarte(string a, string b) {
        string[] delA = a.Split('-');
        string[] delB = b.Split('-');
        for (int i = 0; i < Math.Min(delA.Length, delB.Length); i++) {
            int rezultat = int.TryParse(delA[i], out int x) && int.TryParse(delB[i], out int y)
                ? x.CompareTo(y)
                : string.Compare(delA[i], delB[i], StringComparison.OrdinalIgnoreCase);
            if (rezultat != 0)
                return rezultat;
        }
        return delA.Length.CompareTo(delB.Length);
    }

    private void Tabela_Sorting(object sender, DataGridSortingEventArgs e) {
        e.Handled = true; // sortiramo sami (preko svih strana), ne DataGrid (samo trenutnu stranu)

        if (_sortKolona == e.Column) {
            _rastuce = !_rastuce;
        } else {
            if (_sortKolona != null)
                _sortKolona.SortDirection = null;
            _sortKolona = e.Column;
            _rastuce = true;
        }
        Prikazi();
    }

    private void Pretrazi() {
        try {
            _rezultat = App.PosetilacController.Pretrazi(PretragaPolje.Text);
            _upit = PretragaPolje.Text;
            _strana = 0;
            Prikazi();
        } catch (ValidacijaException ex) {
            MessageBox.Show(Window.GetWindow(this), Poruke.Prevedi(ex), Jezik.T("NaslovPretraga"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e) {
        Pretrazi();
    }

    private void PretragaPolje_KeyDown(object sender, KeyEventArgs e) {
        if (e.Key == Key.Enter)
            Pretrazi();
    }

    private void Prethodna_Click(object sender, RoutedEventArgs e) {
        _strana--;
        Prikazi();
    }

    private void Sledeca_Click(object sender, RoutedEventArgs e) {
        _strana++;
        Prikazi();
    }
}
