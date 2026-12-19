using System.Windows.Input;

namespace WpfClient;

// Komande glavnog prozora. Svaka ima svoju precicu (akcelerator), a stavka menija
// koja koristi komandu sama prikaze tu precicu pored naziva.
public static class Komande {
    public static readonly RoutedUICommand Novi = Napravi("New", nameof(Novi), Key.N, ModifierKeys.Control);
    public static readonly RoutedUICommand Sacuvaj = Napravi("Save", nameof(Sacuvaj), Key.S, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriPosetioce = Napravi("Posetioci", nameof(OtvoriPosetioce), Key.D1, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriKnjige = Napravi("Knjige", nameof(OtvoriKnjige), Key.D2, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriAutore = Napravi("Autori", nameof(OtvoriAutore), Key.D3, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriIzdavace = Napravi("Izdavaci", nameof(OtvoriIzdavace), Key.D4, ModifierKeys.Control);
    public static readonly RoutedUICommand Zatvori = Napravi("Close", nameof(Zatvori), Key.Q, ModifierKeys.Control);
    public static readonly RoutedUICommand Izmeni = Napravi("Edit", nameof(Izmeni), Key.E, ModifierKeys.Control);
    public static readonly RoutedUICommand Obrisi = Napravi("Delete", nameof(Obrisi), Key.D, ModifierKeys.Control);
    public static readonly RoutedUICommand PosetiociAutora = Napravi("Posetioci autora", nameof(PosetiociAutora), Key.A, ModifierKeys.Control | ModifierKeys.Shift);
    public static readonly RoutedUICommand PoredjenjeKnjiga = Napravi("Poređenje po knjigama", nameof(PoredjenjeKnjiga), Key.K, ModifierKeys.Control | ModifierKeys.Shift);
    public static readonly RoutedUICommand JezikSrpski = Napravi("Srpski", nameof(JezikSrpski), Key.D1, ModifierKeys.Control | ModifierKeys.Alt);
    public static readonly RoutedUICommand JezikEngleski = Napravi("English", nameof(JezikEngleski), Key.D2, ModifierKeys.Control | ModifierKeys.Alt);
    public static readonly RoutedUICommand OAplikaciji = Napravi("About", nameof(OAplikaciji), Key.F1, ModifierKeys.None);

    private static RoutedUICommand Napravi(string tekst, string ime, Key taster, ModifierKeys modifikatori) {
        return new RoutedUICommand(tekst, ime, typeof(Komande),
            new InputGestureCollection { new KeyGesture(taster, modifikatori) });
    }
}
