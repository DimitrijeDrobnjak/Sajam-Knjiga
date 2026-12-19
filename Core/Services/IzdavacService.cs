using System;
using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.Services;

public class IzdavacService {
    private const int MinGodinaIskustvaSefa = 5;

    private readonly IDao<Izdavac> _izdavaci;
    private readonly IDao<Autor> _autori;
    private readonly IDao<Knjiga> _knjige;

    public IzdavacService(
        IDao<Izdavac> izdavaci,
        IDao<Autor> autori,
        IDao<Knjiga> knjige) {
        _izdavaci = izdavaci;
        _autori = autori;
        _knjige = knjige;
    }

    public List<Izdavac> GetAll() => _izdavaci.GetAll();

    public Izdavac? GetById(int id) => _izdavaci.GetById(id);

    public List<Autor> GetAutori() => _autori.GetAll();

    public List<Knjiga> GetKnjige() => _knjige.GetAll();

    public Autor? GetAutor(int id) => _autori.GetById(id);

    public Knjiga? GetKnjiga(int id) => _knjige.GetById(id);

    public Izdavac Add(Izdavac izdavac) {
        Validate(izdavac, 0);
        _izdavaci.Add(izdavac);
        PovezKnjige(izdavac, new List<Knjiga>());
        return izdavac;
    }

    public void Update(int id, Izdavac izmene) {
        Izdavac postojeci = _izdavaci.GetById(id)
            ?? throw new ValidacijaException("Izdavac sa datim Id ne postoji.");

        Validate(izmene, id);

        List<Knjiga> stareKnjige = postojeci.Knjige.ToList();

        postojeci.Sifra = izmene.Sifra;
        postojeci.Naziv = izmene.Naziv;
        postojeci.Sef = izmene.Sef;
        postojeci.Autori = izmene.Autori;
        postojeci.Knjige = izmene.Knjige;
        _izdavaci.Update(postojeci);

        PovezKnjige(postojeci, stareKnjige);
    }

    // knjige ostaju, ali bez izdavaca
    public void Delete(int id) {
        if (_izdavaci.GetById(id) == null)
            throw new ValidacijaException("Izdavac sa datim Id ne postoji.");

        foreach (Knjiga knjiga in _knjige.GetAll().Where(x => x.Izdavac?.Id == id)) {
            knjiga.Izdavac = null;
            _knjige.Update(knjiga);
        }

        _izdavaci.Delete(id);
    }

    // Autori koji imaju bar jednu knjigu kod ovog izdavaca.
    public List<Autor> AutoriKojiSuIzdavali(Izdavac izdavac) {
        return izdavac.Knjige
            .SelectMany(k => k.Autori)
            .DistinctBy(a => a.Id)
            .OrderBy(a => a.Prezime)
            .ThenBy(a => a.Ime)
            .ToList();
    }

    public void PostaviSefa(int izdavacId, int autorId) {
        Izdavac izdavac = _izdavaci.GetById(izdavacId)
            ?? throw new ValidacijaException("Izdavac sa datim Id ne postoji.");
        Autor autor = _autori.GetById(autorId)
            ?? throw new ValidacijaException("Autor sa datim Id ne postoji.");

        if (autor.GodineIskustva < MinGodinaIskustvaSefa)
            throw new ValidacijaException(
                $"Autor {autor.Ime} {autor.Prezime} ima {autor.GodineIskustva} godina iskustva, " +
                $"a šef izdavača mora imati najmanje {MinGodinaIskustvaSefa}.");

        izdavac.Sef = autor;
        if (!izdavac.Autori.Any(a => a.Id == autor.Id))
            izdavac.Autori.Add(autor);
        _izdavaci.Update(izdavac);
    }

    private void Validate(Izdavac i, int excludeId) {
        Validator.Obavezno(i.Sifra, "Sifra");
        Validator.Obavezno(i.Naziv, "Naziv");

        bool sifraZauzeta = _izdavaci.GetAll().Any(x =>
            x.Id != excludeId &&
            string.Equals(x.Sifra, i.Sifra, StringComparison.OrdinalIgnoreCase));
        if (sifraZauzeta)
            throw new ValidacijaException("Izdavac sa tom sifrom vec postoji.");

        if (i.Sef == null || _autori.GetById(i.Sef.Id) == null)
            throw new ValidacijaException("Autor koji je zadat kao sef ne postoji.");
        if (i.Sef.GodineIskustva < MinGodinaIskustvaSefa)
            throw new ValidacijaException(
                $"Sef izdavaca mora imati najmanje {MinGodinaIskustvaSefa} godina iskustva (ovaj autor ima {i.Sef.GodineIskustva}).");

        i.Autori = i.Autori.DistinctBy(x => x.Id).ToList();
        foreach (Autor autor in i.Autori) {
            if (_autori.GetById(autor.Id) == null)
                throw new ValidacijaException($"Autor sa Id {autor.Id} ne postoji.");
        }
        if (!i.Autori.Any(x => x.Id == i.Sef.Id))
            i.Autori.Add(i.Sef);

        i.Knjige = i.Knjige.DistinctBy(x => x.Id).ToList();
        foreach (Knjiga knjiga in i.Knjige) {
            if (_knjige.GetById(knjiga.Id) == null)
                throw new ValidacijaException($"Knjiga sa Id {knjiga.Id} ne postoji.");
        }
    }

    // Odrzava obe strane veze: Izdavac.Knjige <-> Knjiga.Izdavac
    private void PovezKnjige(Izdavac izdavac, List<Knjiga> stareKnjige) {
        foreach (Knjiga uklonjena in stareKnjige.Where(s => !izdavac.Knjige.Any(n => n.Id == s.Id))) {
            if (uklonjena.Izdavac?.Id == izdavac.Id) {
                uklonjena.Izdavac = null;
                _knjige.Update(uklonjena);
            }
        }

        foreach (Knjiga knjiga in izdavac.Knjige) {
            Izdavac? stariIzdavac = knjiga.Izdavac;
            if (stariIzdavac != null && stariIzdavac.Id != izdavac.Id) {
                stariIzdavac.Knjige.RemoveAll(x => x.Id == knjiga.Id);
                _izdavaci.Update(stariIzdavac);
            }

            if (knjiga.Izdavac?.Id != izdavac.Id) {
                knjiga.Izdavac = izdavac;
                _knjige.Update(knjiga);
            }
        }
    }
}
