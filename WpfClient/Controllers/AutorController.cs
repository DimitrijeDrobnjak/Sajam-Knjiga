
using System;
using System.Collections.Generic;
using Core.Models;
using Core.Services;

namespace WpfClient.Controllers;

public class AutorController {
    private readonly AutorService _service;

    public event Action? PodaciPromenjeni;

    public AutorController(AutorService service) {
        _service = service;
    }

    public List<Autor> GetAll() => _service.GetAll();

    public Autor? GetById(int id) => _service.GetById(id);

    public Autor Dodaj(Autor autor) {
        Autor dodat = _service.Add(autor);
        PodaciPromenjeni?.Invoke();
        return dodat;
    }

    public void Izmeni(Autor autor) {
        _service.Update(autor);
        PodaciPromenjeni?.Invoke();
    }

    public void Obrisi(int id) {
        _service.Delete(id);
        PodaciPromenjeni?.Invoke();
    }
}
