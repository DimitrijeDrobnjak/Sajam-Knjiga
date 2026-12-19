using System;
using System.Collections.Generic;
using Core.Models;
using Core.Services;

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
