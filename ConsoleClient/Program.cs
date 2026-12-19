using System;
using System.Text;
using ConsoleClient.Views;
using ConsoleClient.Utils;
using Core.DAO;
using Core.Interfaces;
using Core.Models;
using Core.Services;

namespace ConsoleClient;

public static class Program {
    public static void Main() {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Jedna instanca DAO-a po entitetu, deli se izmedju svih servisa
        // (dva DAO objekta za isti fajl bi se razilazila u memoriji).
        IDao<Adresa> adrese = new AdresaDao();
        IDao<Posetilac> posetioci = new PosetilacDao();
        IDao<Autor> autori = new AutorDao();
        IDao<Knjiga> knjige = new KnjigaDao();
        IDao<Kupovina> kupovine = new KupovinaDao();
        IDao<Izdavac> izdavaci = new IzdavacDao();
        Povezivanje.PoveziSve(adrese, posetioci, autori, knjige, kupovine, izdavaci);

        PosetilacView posetilacView =
            new PosetilacView(new PosetilacService(posetioci, adrese, kupovine, knjige));
        KupovinaView kupovinaView =
            new KupovinaView(new KupovinaService(kupovine, posetioci, knjige));
        IzdavacView izdavacView =
            new IzdavacView(new IzdavacService(izdavaci, autori, knjige));

        AdresaView adresaView = new AdresaView(new AdresaService(adrese));
        AutorView autorView = new AutorView(new AutorService(autori, knjige), new AdresaService(adrese));
        KnjigaView knjigaView = new KnjigaView(new KnjigaService(knjige, izdavaci));

        while (true) {
            Console.WriteLine();
            Console.WriteLine("===== SAJAM KNJIGA =====");
            Console.WriteLine("1. Posetioci");
            Console.WriteLine("2. Kupovine");
            Console.WriteLine("3. Izdavaci");
            Console.WriteLine("4. Adrese");
            Console.WriteLine("5. Autori");
            Console.WriteLine("6. Knjige");
            Console.WriteLine("0. Izlaz");

            string izbor = ConsoleInput.ReadString("Izbor");
            switch (izbor) {
                case "1": posetilacView.Meni(); break;
                case "2": kupovinaView.Meni(); break;
                case "3": izdavacView.Meni(); break;
                case "4": adresaView.Meni(); break;
                case "5": autorView.Meni(); break;
                case "6": knjigaView.Meni(); break;
                case "0": return;
                default: Console.WriteLine("Nepoznata opcija."); break;
            }
        }
    }
}
