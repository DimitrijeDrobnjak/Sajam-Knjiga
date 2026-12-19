using System;
using System.Collections.Generic;
using System.Linq;
using Core.Models;
using Core.Services;
using Core.Utils;
using WpfClient.Lokalizacija;

namespace WpfClient.Controllers;

// Posrednik izmedju prozora (View) i servisa (Model).
// Prozori ne zovu servis direktno, nego kontroler, a kontroler posle svake
// promene javi (dogadjaj PodaciPromenjeni) da prozori osveze svoje tabele.
public class PosetilacController {
    private readonly PosetilacService _service;

    public event Action? PodaciPromenjeni;

    public PosetilacController(PosetilacService service) {
        _service = service;
    }

    public List<Posetilac> GetAll() => _service.GetAll();

    public Posetilac? GetById(int id) => _service.GetById(id);

    public string AdresaTekst(Posetilac posetilac) => _service.AdresaTekst(posetilac);

    // Upit ima jednu, dve ili tri reci odvojene zarezom (velika i mala slova nisu bitna):
    //   prezime  |  prezime, ime  |  br. clanske karte, ime, prezime
    public List<Posetilac> Pretrazi(string upit) => Filtriraj(GetAll(), upit);

    // Ista pravila pretrage za bilo koji spisak posetilaca (koriste ih i izvestaji).
    public static List<Posetilac> Filtriraj(IEnumerable<Posetilac> posetioci, string upit) {
        string[] reci = upit.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (reci.Length > 3)
            throw new ValidacijaException(Jezik.T("GreskaUpitTriReci"));

        return reci.Length switch {
            0 => posetioci.ToList(),
            1 => posetioci.Where(p => Sadrzi(p.Prezime, reci[0])).ToList(),
            2 => posetioci.Where(p => Sadrzi(p.Prezime, reci[0]) && Sadrzi(p.Ime, reci[1])).ToList(),
            _ => posetioci.Where(p => Sadrzi(p.BrojClanskeKarte, reci[0]) && Sadrzi(p.Ime, reci[1])
                                      && Sadrzi(p.Prezime, reci[2])).ToList()
        };
    }

    public List<Posetilac> PosetiociSaKnjigamaAutora(Autor autor) =>
        _service.PosetiociSaKnjigamaAutoraNaListiZelja(autor.Id);

    public List<Posetilac> ImajuObeKnjigeNaListiZelja(Knjiga prva, Knjiga druga) =>
        _service.ImajuObeKnjigeNaListiZelja(prva.Id, druga.Id);

    public List<Posetilac> KupiliPrvuANisuDrugu(Knjiga prva, Knjiga druga) =>
        _service.KupiliPrvuANisuDrugu(prva.Id, druga.Id);

    public List<Knjiga> KnjigeZaListuZelja(Posetilac posetilac) => _service.KnjigeZaListuZelja(posetilac);

    public void DodajNaListuZelja(Posetilac posetilac, Knjiga knjiga) {
        _service.DodajNaListuZelja(posetilac.Id, knjiga.Id);
        PodaciPromenjeni?.Invoke();
    }

    private static bool Sadrzi(string tekst, string deo) {
        return tekst.Contains(deo, StringComparison.CurrentCultureIgnoreCase);
    }

    public Posetilac Dodaj(Posetilac posetilac, Adresa adresa) {
        Posetilac dodat = _service.Add(posetilac, adresa);
        PodaciPromenjeni?.Invoke();
        return dodat;
    }

    public void Izmeni(int id, Posetilac izmene, Adresa adresa) {
        _service.Update(id, izmene, adresa);
        PodaciPromenjeni?.Invoke();
    }

    public void Obrisi(int id) {
        _service.Delete(id);
        PodaciPromenjeni?.Invoke();
    }
}
