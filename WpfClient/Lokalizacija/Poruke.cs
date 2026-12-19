using System.Collections.Generic;
using System.Text.RegularExpressions;
using Core.Utils;

namespace WpfClient.Lokalizacija;

// Servisi iz Core bacaju ValidacijaException sa porukom na srpskom (bez dijakritika).
// Ovde se poznate poruke prevode u kljuc recnika, pa se prikazuju na izabranom jeziku.
// Nepoznata poruka se prikazuje onakva kakva je.
public static class Poruke {
    private static readonly Dictionary<string, string> Kljucevi = new Dictionary<string, string> {
        ["Posetilac sa tim brojem clanske karte vec postoji."] = "CorePosetilacKartaPostoji",
        ["Posetilac sa datim Id ne postoji."] = "CorePosetilacNePostoji",
        ["Knjiga sa datim Id ne postoji."] = "CoreKnjigaNePostoji",
        ["Knjiga sa tim ID-om ne postoji!"] = "CoreKnjigaNePostoji",
        ["Autor sa datim Id ne postoji."] = "CoreAutorNePostoji",
        ["Autor sa tim ID-om ne postoji!"] = "CoreAutorNePostoji",
        ["Izdavac sa datim Id ne postoji."] = "CoreIzdavacNePostoji",
        ["Izdavac sa tim ID-om ne postoji!"] = "CoreIzdavacNePostoji",
        ["Kupovina sa datim Id ne postoji."] = "CoreKupovinaNePostoji",
        ["Knjiga je vec na listi zelja."] = "CoreKnjigaVecNaListi",
        ["Posetilac je vec kupio ovu knjigu."] = "CoreVecKupio",
        ["Knjiga sa tim ISBN brojem vec postoji."] = "CoreIsbnPostoji",
        ["Godina izdanja nije ispravna!"] = "CoreGodinaIzdanja",
        ["Cena ne moze biti negativna!"] = "CoreCena",
        ["Broj strana mora biti veci od nule!"] = "CoreBrojStrana",
        ["Autor vec ima ovu knjigu."] = "CoreAutorVecImaKnjigu",
        ["Ocena mora biti izmedju 1 i 5."] = "CoreOcena",
        ["Datum kupovine ne moze biti u buducnosti."] = "CoreDatumKupovine",
    };

    // IzdavacService.PostaviSefa: "Autor <ime prezime> ima <n> godina iskustva, a šef izdavača mora imati najmanje <m>."
    private static readonly Regex SefIskustvo =
        new Regex(@"^Autor (.+) ima (\d+) godina iskustva, a šef izdavača mora imati najmanje (\d+)\.$");

    public static string Prevedi(ValidacijaException ex) {
        if (Kljucevi.TryGetValue(ex.Message, out string? kljuc))
            return Jezik.T(kljuc);

        Match m = SefIskustvo.Match(ex.Message);
        if (m.Success)
            return Jezik.T("CoreSefIskustvo", m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value);

        return ex.Message;
    }
}
