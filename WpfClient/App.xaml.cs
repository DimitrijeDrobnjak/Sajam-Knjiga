using System;
using System.Collections.Generic;
using System.Windows;
using Core.DAO;
using Core.Interfaces;
using Core.Models;
using Core.Services;
using WpfClient.Controllers;

namespace WpfClient;

public partial class App : Application {
    // Kontroleri se prave jednom, pri pokretanju, i svi prozori koriste iste.
    public static PosetilacController PosetilacController { get; private set; } = null!;
    public static KupovinaController KupovinaController { get; private set; } = null!;
    public static IzdavacController IzdavacController { get; private set; } = null!;
    public static KnjigaController KnjigaController { get; private set; } = null!;
    public static AutorController AutorController { get; private set; } = null!;

    private static readonly List<Action> _cuvanja = new List<Action>();

    protected override void OnStartup(StartupEventArgs e) {
        // Jedan DAO po fajlu, deli se izmedju svih servisa (isto kao u konzolnoj aplikaciji).
        IDao<Adresa> adrese = new AdresaDao();
        IDao<Posetilac> posetioci = new PosetilacDao();
        IDao<Autor> autori = new AutorDao();
        IDao<Knjiga> knjige = new KnjigaDao();
        IDao<Kupovina> kupovine = new KupovinaDao();
        IDao<Izdavac> izdavaci = new IzdavacDao();
        Povezivanje.PoveziSve(adrese, posetioci, autori, knjige, kupovine, izdavaci);
        _cuvanja.AddRange(new Action[] { adrese.Save, posetioci.Save, autori.Save, knjige.Save, kupovine.Save, izdavaci.Save });

        PosetilacController = new PosetilacController(new PosetilacService(posetioci, adrese, kupovine, knjige));
        KupovinaController = new KupovinaController(new KupovinaService(kupovine, posetioci, knjige));
        IzdavacController = new IzdavacController(new IzdavacService(izdavaci, autori, knjige));
        KnjigaController = new KnjigaController(new KnjigaService(knjige, izdavaci));
        AutorController = new AutorController(new AutorService(autori, knjige));

        base.OnStartup(e);
    }

    // Upisuje trenutno stanje svih entiteta u njihove fajlove (File > Save i zatvaranje aplikacije).
    public static void SacuvajSve() {
        foreach (Action sacuvaj in _cuvanja)
            sacuvaj();
    }
}
