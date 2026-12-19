using System;
using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.Services;

public class PosetilacService {
    private readonly IDao<Posetilac> _posetioci;
    private readonly IDao<Adresa> _adrese;
    private readonly IDao<Kupovina> _kupovine;
    private readonly IDao<Knjiga> _knjige;

    public PosetilacService(
        IDao<Posetilac> posetioci,
        IDao<Adresa> adrese,
        IDao<Kupovina> kupovine,
        IDao<Knjiga> knjige) {
        _posetioci = posetioci;
        _adrese = adrese;
        _kupovine = kupovine;
        _knjige = knjige;
    }

    public List<Posetilac> GetAll() => _posetioci.GetAll();

    public Posetilac? GetById(int id) => _posetioci.GetById(id);

    public Adresa? GetAdresa(Posetilac posetilac) => posetilac.Adresa;

    public string AdresaTekst(Posetilac posetilac) {
        Adresa? a = posetilac.Adresa;
        return a == null ? "-" : $"{a.Ulica} {a.Broj}, {a.Grad}, {a.Drzava}";
    }

    public Posetilac Add(Posetilac posetilac, Adresa adresa) {
        Validate(posetilac, adresa, 0);

        posetilac.Adresa = _adrese.Add(adresa);
        posetilac.Kupovine = new List<Kupovina>();
        posetilac.ListaZelja = new List<Knjiga>();
        posetilac.ProsecnaOcena = 0;
        return _posetioci.Add(posetilac);
    }

    // kupovine, lista zelja i prosecna ocena se ne menjaju rucno
    public void Update(int id, Posetilac izmene, Adresa adresa) {
        Posetilac postojeci = _posetioci.GetById(id)
            ?? throw new ValidacijaException("Posetilac sa datim Id ne postoji.");

        Validate(izmene, adresa, id);

        postojeci.BrojClanskeKarte = izmene.BrojClanskeKarte;
        postojeci.Ime = izmene.Ime;
        postojeci.Prezime = izmene.Prezime;
        postojeci.DatumRodjenja = izmene.DatumRodjenja;
        postojeci.Telefon = izmene.Telefon;
        postojeci.Email = izmene.Email;
        postojeci.GodinaClanstva = izmene.GodinaClanstva;
        postojeci.Status = izmene.Status;

        Adresa? staraAdresa = postojeci.Adresa;
        if (staraAdresa != null) {
            staraAdresa.Ulica = adresa.Ulica;
            staraAdresa.Broj = adresa.Broj;
            staraAdresa.Grad = adresa.Grad;
            staraAdresa.Drzava = adresa.Drzava;
            _adrese.Update(staraAdresa);
        } else {
            postojeci.Adresa = _adrese.Add(adresa);
        }

        _posetioci.Update(postojeci);
    }

    // brise i njegove kupovine i uklanja ga sa knjiga
    public void Delete(int id) {
        Posetilac posetilac = _posetioci.GetById(id)
            ?? throw new ValidacijaException("Posetilac sa datim Id ne postoji.");

        foreach (Kupovina kupovina in _kupovine.GetAll().Where(x => x.Posetilac?.Id == id))
            _kupovine.Delete(kupovina.Id);

        foreach (Knjiga knjiga in _knjige.GetAll()) {
            int uklonjenoKupili = knjiga.PosetiociKupili.RemoveAll(x => x.Id == id);
            int uklonjenoZelja = knjiga.PosetiociZelja.RemoveAll(x => x.Id == id);
            if (uklonjenoKupili + uklonjenoZelja > 0)
                _knjige.Update(knjiga);
        }

        if (posetilac.Adresa != null)
            _adrese.Delete(posetilac.Adresa.Id);
        _posetioci.Delete(id);
    }

    // Knjige koje posetilac nema ni u kupljenim ni na listi zelja.
    public List<Knjiga> KnjigeZaListuZelja(Posetilac posetilac) {
        return _knjige.GetAll()
            .Where(k => !posetilac.ListaZelja.Any(z => z.Id == k.Id)
                        && !posetilac.Kupovine.Any(ku => ku.Knjiga?.Id == k.Id))
            .ToList();
    }

    public void DodajNaListuZelja(int posetilacId, int knjigaId) {
        Posetilac posetilac = _posetioci.GetById(posetilacId)
            ?? throw new ValidacijaException("Posetilac sa datim Id ne postoji.");
        Knjiga knjiga = _knjige.GetById(knjigaId)
            ?? throw new ValidacijaException("Knjiga sa datim Id ne postoji.");

        if (posetilac.ListaZelja.Any(z => z.Id == knjiga.Id))
            throw new ValidacijaException("Knjiga je vec na listi zelja.");
        if (posetilac.Kupovine.Any(ku => ku.Knjiga?.Id == knjiga.Id))
            throw new ValidacijaException("Posetilac je vec kupio ovu knjigu.");

        posetilac.ListaZelja.Add(knjiga);
        if (!knjiga.PosetiociZelja.Any(x => x.Id == posetilac.Id))
            knjiga.PosetiociZelja.Add(posetilac);

        _posetioci.Update(posetilac);
        _knjige.Update(knjiga);
    }

    // #autor_posetioci: posetioci koji na listi zelja imaju bar jednu knjigu datog autora (svaki jednom).
    public List<Posetilac> PosetiociSaKnjigamaAutoraNaListiZelja(int autorId) {
        return _posetioci.GetAll()
            .Where(p => p.ListaZelja.Any(k => k.Autori.Any(a => a.Id == autorId)))
            .ToList();
    }

    // #posetilac_uslov_knjiga, grupa 1: obe knjige su na listi zelja.
    public List<Posetilac> ImajuObeKnjigeNaListiZelja(int prvaId, int drugaId) {
        return _posetioci.GetAll()
            .Where(p => p.ListaZelja.Any(k => k.Id == prvaId) && p.ListaZelja.Any(k => k.Id == drugaId))
            .ToList();
    }

    // #posetilac_uslov_knjiga, grupa 2: kupili prvu, a nisu kupili drugu.
    public List<Posetilac> KupiliPrvuANisuDrugu(int prvaId, int drugaId) {
        return _posetioci.GetAll()
            .Where(p => p.Kupovine.Any(k => k.Knjiga?.Id == prvaId) && !p.Kupovine.Any(k => k.Knjiga?.Id == drugaId))
            .ToList();
    }

    private void Validate(Posetilac p, Adresa a, int excludeId) {
        Validator.ProveriClanskuKartu(p.BrojClanskeKarte);
        bool kartaZauzeta = _posetioci.GetAll().Any(x =>
            x.Id != excludeId &&
            string.Equals(x.BrojClanskeKarte, p.BrojClanskeKarte, StringComparison.OrdinalIgnoreCase));
        if (kartaZauzeta)
            throw new ValidacijaException("Posetilac sa tim brojem clanske karte vec postoji.");

        Validator.Obavezno(p.Ime, "Ime");
        Validator.Obavezno(p.Prezime, "Prezime");
        Validator.ProveriDatumRodjenja(p.DatumRodjenja);
        Validator.ProveriTelefon(p.Telefon);
        Validator.ProveriEmail(p.Email);

        if (p.GodinaClanstva <= 0)
            throw new ValidacijaException("Godina clanstva mora biti pozitivan broj.");

        Validator.Obavezno(a.Ulica, "Ulica");
        Validator.Obavezno(a.Broj, "Broj");
        Validator.Obavezno(a.Grad, "Grad");
        Validator.Obavezno(a.Drzava, "Drzava");
    }
}
