using System;
using System.Collections.Generic;
using Core.Models;
using Core.Services;

namespace WpfClient.Controllers;

public class IzdavacController {
    private readonly IzdavacService _service;

    public event Action? PodaciPromenjeni;

    public IzdavacController(IzdavacService service) {
        _service = service;
    }

    public List<Izdavac> GetAll() => _service.GetAll();

    public Izdavac? GetById(int id) => _service.GetById(id);

    public List<Autor> GetAutori() => _service.GetAutori();

    public List<Knjiga> GetKnjige() => _service.GetKnjige();

    public List<Autor> AutoriKojiSuIzdavali(Izdavac izdavac) => _service.AutoriKojiSuIzdavali(izdavac);

    public void PostaviSefa(Izdavac izdavac, Autor autor) {
        _service.PostaviSefa(izdavac.Id, autor.Id);
        PodaciPromenjeni?.Invoke();
    }

    public Izdavac Dodaj(Izdavac izdavac) {
        Izdavac dodat = _service.Add(izdavac);
        PodaciPromenjeni?.Invoke();
        return dodat;
    }

    public void Izmeni(int id, Izdavac izmene) {
        _service.Update(id, izmene);
        PodaciPromenjeni?.Invoke();
    }

    public void Obrisi(int id) {
        _service.Delete(id);
        PodaciPromenjeni?.Invoke();
    }
}
