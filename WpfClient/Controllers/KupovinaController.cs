using System;
using System.Collections.Generic;
using Core.Models;
using Core.Services;

namespace WpfClient.Controllers;

public class KupovinaController {
    private readonly KupovinaService _service;

    public event Action? PodaciPromenjeni;

    public KupovinaController(KupovinaService service) {
        _service = service;
    }

    public List<Kupovina> GetAll() => _service.GetAll();

    public Kupovina? GetById(int id) => _service.GetById(id);

    public Kupovina Dodaj(Kupovina kupovina) {
        Kupovina dodata = _service.Add(kupovina);
        PodaciPromenjeni?.Invoke();
        return dodata;
    }

    public void Izmeni(int id, DateTime datum, int ocena, string komentar) {
        _service.Update(id, datum, ocena, komentar);
        PodaciPromenjeni?.Invoke();
    }

    public void Ponisti(int id) {
        _service.Ponisti(id);
        PodaciPromenjeni?.Invoke();
    }

    public void Obrisi(int id) {
        _service.Delete(id);
        PodaciPromenjeni?.Invoke();
    }
}
