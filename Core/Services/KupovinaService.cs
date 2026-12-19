using System;
using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.Services;

public class KupovinaService {
    private readonly IDao<Kupovina> _kupovine;
    private readonly IDao<Posetilac> _posetioci;
    private readonly IDao<Knjiga> _knjige;

    public KupovinaService(
        IDao<Kupovina> kupovine,
        IDao<Posetilac> posetioci,
        IDao<Knjiga> knjige) {
        _kupovine = kupovine;
        _posetioci = posetioci;
        _knjige = knjige;
    }

    public List<Kupovina> GetAll() => _kupovine.GetAll();

    public Kupovina? GetById(int id) => _kupovine.GetById(id);

    public List<Posetilac> GetPosetioci() => _posetioci.GetAll();

    public List<Knjiga> GetKnjige() => _knjige.GetAll();

    public Posetilac? GetPosetilac(int id) => _posetioci.GetById(id);

    public Knjiga? GetKnjiga(int id) => _knjige.GetById(id);

    public Kupovina Add(Kupovina kupovina) {
        Posetilac posetilac = (kupovina.Posetilac == null ? null : _posetioci.GetById(kupovina.Posetilac.Id))
            ?? throw new ValidacijaException("Posetilac sa datim Id ne postoji.");
        Knjiga knjiga = (kupovina.Knjiga == null ? null : _knjige.GetById(kupovina.Knjiga.Id))
            ?? throw new ValidacijaException("Knjiga sa datim Id ne postoji.");

        ValidirajPolja(kupovina.DatumKupovine, kupovina.Ocena);

        kupovina.Posetilac = posetilac;
        kupovina.Knjiga = knjiga;
        _kupovine.Add(kupovina);

        posetilac.Kupovine.Add(kupovina);
        if (!knjiga.PosetiociKupili.Any(x => x.Id == posetilac.Id))
            knjiga.PosetiociKupili.Add(posetilac);

        AzurirajProsek(posetilac);
        _posetioci.Update(posetilac);
        _knjige.Update(knjiga);
        return kupovina;
    }

    // posetilac i knjiga se ne menjaju; za to obrisati i ponovo uneti kupovinu
    public void Update(int id, DateTime datum, int ocena, string komentar) {
        Kupovina kupovina = _kupovine.GetById(id)
            ?? throw new ValidacijaException("Kupovina sa datim Id ne postoji.");

        ValidirajPolja(datum, ocena);

        kupovina.DatumKupovine = datum;
        kupovina.Ocena = ocena;
        kupovina.Komentar = komentar;
        _kupovine.Update(kupovina);

        Posetilac? posetilac = kupovina.Posetilac;
        if (posetilac != null) {
            AzurirajProsek(posetilac);
            _posetioci.Update(posetilac);
        }
    }

    public void Delete(int id) {
        Kupovina kupovina = _kupovine.GetById(id)
            ?? throw new ValidacijaException("Kupovina sa datim Id ne postoji.");

        _kupovine.Delete(id);

        Posetilac? posetilac = kupovina.Posetilac;
        if (posetilac != null) {
            posetilac.Kupovine.RemoveAll(x => x.Id == id);
            AzurirajProsek(posetilac);
            _posetioci.Update(posetilac);
        }

        Knjiga? knjiga = kupovina.Knjiga;
        bool istaKnjigaJosKupljena = posetilac != null
            && posetilac.Kupovine.Any(x => x.Knjiga?.Id == knjiga?.Id);
        if (knjiga != null && posetilac != null && !istaKnjigaJosKupljena) {
            knjiga.PosetiociKupili.RemoveAll(x => x.Id == posetilac.Id);
            _knjige.Update(knjiga);
        }
    }

    // Ponistena kupovina se brise, a knjiga se vraca na listu zelja posetioca.
    public void Ponisti(int id) {
        Kupovina kupovina = _kupovine.GetById(id)
            ?? throw new ValidacijaException("Kupovina sa datim Id ne postoji.");
        Posetilac? posetilac = kupovina.Posetilac;
        Knjiga? knjiga = kupovina.Knjiga;

        Delete(id);

        if (posetilac == null || knjiga == null)
            return;
        bool vecNaListi = posetilac.ListaZelja.Any(z => z.Id == knjiga.Id);
        bool josKupljena = posetilac.Kupovine.Any(x => x.Knjiga?.Id == knjiga.Id);
        if (vecNaListi || josKupljena)
            return;

        posetilac.ListaZelja.Add(knjiga);
        if (!knjiga.PosetiociZelja.Any(x => x.Id == posetilac.Id))
            knjiga.PosetiociZelja.Add(posetilac);
        _posetioci.Update(posetilac);
        _knjige.Update(knjiga);
    }

    private void AzurirajProsek(Posetilac posetilac) {
        List<int> ocene = posetilac.Kupovine.Select(x => x.Ocena).ToList();
        posetilac.ProsecnaOcena = ocene.Count == 0 ? 0 : Math.Round(ocene.Average(), 2);
    }

    private static void ValidirajPolja(DateTime datum, int ocena) {
        if (ocena < 1 || ocena > 5)
            throw new ValidacijaException("Ocena mora biti izmedju 1 i 5.");
        if (datum.Date > DateTime.Today)
            throw new ValidacijaException("Datum kupovine ne moze biti u buducnosti.");
    }
}
