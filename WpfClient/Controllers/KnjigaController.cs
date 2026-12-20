
using System;
using System.Collections.Generic;
using Core.Models;
using Core.Services;

namespace WpfClient.Controllers;

public class KnjigaController
{
    private readonly KnjigaService _service;

    public event Action? PodaciPromenjeni;

    public KnjigaController(KnjigaService service)
    {
        _service = service;
    }

    public List<Knjiga> GetAll() => _service.GetAll();

    public Knjiga? GetById(int id) => _service.GetById(id);

    public Knjiga Dodaj(Knjiga knjiga)
    {
        Knjiga dodata = _service.Add(knjiga);
        PodaciPromenjeni?.Invoke();
        return dodata;
    }

    public void Izmeni(Knjiga knjiga)
    {
        _service.Update(knjiga);
        PodaciPromenjeni?.Invoke();
    }

    public void Obrisi(int id)
    {
        _service.Delete(id);
        PodaciPromenjeni?.Invoke();
    }
}
