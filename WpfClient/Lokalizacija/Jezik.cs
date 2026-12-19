using System;
using System.Linq;
using System.Windows;

namespace WpfClient.Lokalizacija;

// Svi tekstovi interfejsa su u recnicima Tekstovi.sr.xaml i Tekstovi.en.xaml (isti kljucevi).
// U XAML-u se koriste kao {DynamicResource Kljuc}, pa se sami promene kad se promeni jezik;
// u kodu se citaju preko Jezik.T("Kljuc").
public static class Jezik {
    public const string Srpski = "sr";
    public const string Engleski = "en";

    public static string Trenutni { get; private set; } = Srpski;

    // Za tekstove koji se postavljaju iz koda (naslovi dijaloga, status bar...).
    public static event Action? Promenjen;

    public static void Postavi(string jezik) {
        var recnici = Application.Current.Resources.MergedDictionaries;
        ResourceDictionary? stari = recnici.FirstOrDefault(r =>
            r.Source != null && r.Source.OriginalString.Contains("Lokalizacija/Tekstovi."));
        ResourceDictionary novi = new ResourceDictionary {
            Source = new Uri($"pack://application:,,,/Lokalizacija/Tekstovi.{jezik}.xaml", UriKind.Absolute)
        };

        if (stari != null)
            recnici.Remove(stari);
        recnici.Add(novi);

        Trenutni = jezik;
        Promenjen?.Invoke();
    }

    public static string T(string kljuc) {
        return Application.Current.TryFindResource(kljuc) as string ?? kljuc;
    }

    public static string T(string kljuc, params object[] argumenti) {
        return string.Format(T(kljuc), argumenti);
    }
}
