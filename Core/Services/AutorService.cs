using System;
using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.Services;

public class AutorService
{
    private readonly IDao<Autor> _autori;
    private readonly IDao<Knjiga> _knjige;

    public AutorService(IDao<Autor> autori, IDao<Knjiga> knjige)
    {
        _autori = autori;
        _knjige = knjige;
    }

    public List<Autor> GetAll()
    {
        return _autori.GetAll();
    }

    public Autor? GetById(int id)
    {
        return _autori.GetById(id);
    }

    public Autor Add(Autor autor)
    {
        Provera(autor, 0);

        autor.Knjige = new List<Knjiga>();

        return _autori.Add(autor);
    }

    public void Update(Autor autor)
    {
        Autor? postojeci = _autori.GetById(autor.Id);

        if (postojeci == null)
            throw new ValidacijaException("Autor sa tim ID-om ne postoji!");

        Provera(autor, autor.Id);

        postojeci.Ime = autor.Ime;
        postojeci.Prezime = autor.Prezime;
        postojeci.DatumRodjenja = autor.DatumRodjenja;
        postojeci.Adresa = autor.Adresa;
        postojeci.Telefon = autor.Telefon;
        postojeci.Email = autor.Email;
        postojeci.BrojLicneKarte = autor.BrojLicneKarte;
        postojeci.GodineIskustva = autor.GodineIskustva;

        _autori.Update(postojeci);
    }

    public void Delete(int id)
    {
        if (_autori.GetById(id) == null)
            throw new ValidacijaException("Autor sa tim ID-om ne postoji!");

        _autori.Delete(id);
    }

    // Knjige koje ne pripadaju ovom autoru (za dijalog "Dodaj knjigu").
    public List<Knjiga> KnjigeKojeAutorNema(Autor autor)
    {
        return _knjige.GetAll().Where(k => !autor.Knjige.Any(x => x.Id == k.Id)).ToList();
    }

    // Veza autor-knjiga ima dve strane (Autor.Knjige i Knjiga.Autori), pa se menjaju obe.
    public void DodajKnjigu(int autorId, int knjigaId)
    {
        Autor autor = _autori.GetById(autorId)
            ?? throw new ValidacijaException("Autor sa tim ID-om ne postoji!");
        Knjiga knjiga = _knjige.GetById(knjigaId)
            ?? throw new ValidacijaException("Knjiga sa tim ID-om ne postoji!");

        if (autor.Knjige.Any(x => x.Id == knjiga.Id))
            throw new ValidacijaException("Autor vec ima ovu knjigu.");

        autor.Knjige.Add(knjiga);
        if (!knjiga.Autori.Any(x => x.Id == autor.Id))
            knjiga.Autori.Add(autor);

        _autori.Update(autor);
        _knjige.Update(knjiga);
    }

    public void UkloniKnjigu(int autorId, int knjigaId)
    {
        Autor autor = _autori.GetById(autorId)
            ?? throw new ValidacijaException("Autor sa tim ID-om ne postoji!");
        Knjiga knjiga = _knjige.GetById(knjigaId)
            ?? throw new ValidacijaException("Knjiga sa tim ID-om ne postoji!");

        autor.Knjige.RemoveAll(x => x.Id == knjiga.Id);
        knjiga.Autori.RemoveAll(x => x.Id == autor.Id);

        _autori.Update(autor);
        _knjige.Update(knjiga);
    }

    private void Provera(Autor autor, int excludeId)
    {
        Validator.Obavezno(autor.Ime, "Ime");
        Validator.Obavezno(autor.Prezime, "Prezime");
        Validator.ProveriDatumRodjenja(autor.DatumRodjenja);
        Validator.ProveriTelefon(autor.Telefon);
        Validator.ProveriEmail(autor.Email);
        Validator.Obavezno(autor.BrojLicneKarte, "Broj licne karte");

        if (autor.GodineIskustva < 0)
            throw new ValidacijaException("Godine iskustva ne mogu biti negativne.");

        bool licnaKartaZauzeta = _autori.GetAll().Any(x =>
            x.Id != excludeId &&
            string.Equals(x.BrojLicneKarte, autor.BrojLicneKarte, StringComparison.OrdinalIgnoreCase));

        if (licnaKartaZauzeta)
            throw new ValidacijaException("Autor sa tim brojem licne karte vec postoji.");
    }
}
