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

    protected override void OnStartup(StartupEventArgs e) {
        // Jedan DAO po fajlu, deli se izmedju svih servisa (isto kao u konzolnoj aplikaciji).
        IDao<Adresa> adrese = new AdresaDao();
        IDao<Posetilac> posetioci = new PosetilacDao();
        IDao<Autor> autori = new AutorDao();
        IDao<Knjiga> knjige = new KnjigaDao();
        IDao<Kupovina> kupovine = new KupovinaDao();
        IDao<Izdavac> izdavaci = new IzdavacDao();
        Povezivanje.PoveziSve(adrese, posetioci, autori, knjige, kupovine, izdavaci);

        PosetilacController = new PosetilacController(new PosetilacService(posetioci, adrese, kupovine, knjige));
        KupovinaController = new KupovinaController(new KupovinaService(kupovine, posetioci, knjige));
        IzdavacController = new IzdavacController(new IzdavacService(izdavaci, autori, knjige));

        base.OnStartup(e);
    }
}
