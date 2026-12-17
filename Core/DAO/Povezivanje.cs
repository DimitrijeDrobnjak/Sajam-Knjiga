using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;

namespace Core.DAO;

// U CSV fajlovima veze izmedju entiteta stoje kao Id-jevi, pa svaki DAO pri ucitavanju
// napravi "prazne" objekte koji imaju samo Id. Kada se ucitaju svi fajlovi, ova klasa
// te prazne objekte zameni pravim objektima, tako da svi pokazuju na iste instance.
// Veze ka entitetima kojih vise nema se odbacuju.
public static class Povezivanje {
    public static void PoveziSve(
        IDao<Adresa> adrese,
        IDao<Posetilac> posetioci,
        IDao<Autor> autori,
        IDao<Knjiga> knjige,
        IDao<Kupovina> kupovine,
        IDao<Izdavac> izdavaci) {
        foreach (Posetilac p in posetioci.GetAll()) {
            p.Adresa = Nadji(p.Adresa, adrese);
            p.Kupovine = Nadji(p.Kupovine, kupovine);
            p.ListaZelja = Nadji(p.ListaZelja, knjige);
        }

        foreach (Autor a in autori.GetAll()) {
            a.Adresa = Nadji(a.Adresa, adrese);
            a.Knjige = Nadji(a.Knjige, knjige);
        }

        foreach (Knjiga k in knjige.GetAll()) {
            k.Autori = Nadji(k.Autori, autori);
            k.Izdavac = Nadji(k.Izdavac, izdavaci);
            k.PosetiociKupili = Nadji(k.PosetiociKupili, posetioci);
            k.PosetiociZelja = Nadji(k.PosetiociZelja, posetioci);
        }

        foreach (Kupovina k in kupovine.GetAll()) {
            k.Posetilac = Nadji(k.Posetilac, posetioci);
            k.Knjiga = Nadji(k.Knjiga, knjige);
        }

        foreach (Izdavac i in izdavaci.GetAll()) {
            i.Sef = Nadji(i.Sef, autori);
            i.Autori = Nadji(i.Autori, autori);
            i.Knjige = Nadji(i.Knjige, knjige);
        }
    }

    private static T? Nadji<T>(T? prazan, IDao<T> dao) where T : class, IEntity {
        return prazan == null ? null : dao.GetById(prazan.Id);
    }

    private static List<T> Nadji<T>(List<T> prazni, IDao<T> dao) where T : class, IEntity {
        return prazni
            .Select(x => dao.GetById(x.Id))
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();
    }
}
