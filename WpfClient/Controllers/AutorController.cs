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

    public List<Knjiga> KnjigeKojeAutorNema(Autor autor) => _service.KnjigeKojeAutorNema(autor);

    public void DodajKnjigu(Autor autor, Knjiga knjiga) {
        _service.DodajKnjigu(autor.Id, knjiga.Id);
        PodaciPromenjeni?.Invoke();
    }

    public void UkloniKnjigu(Autor autor, Knjiga knjiga) {
        _service.UkloniKnjigu(autor.Id, knjiga.Id);
        PodaciPromenjeni?.Invoke();
    }
}
