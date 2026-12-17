using System.Collections.Generic;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models;

public class Knjiga : IEntity, ICsvRecord {
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Zanr { get; set; } = "";
    public int GodinaIzdanja { get; set; }
    public double Cena { get; set; }
    public int BrojStrana { get; set; }
    public List<Autor> Autori { get; set; } = new List<Autor>();
    public Izdavac? Izdavac { get; set; }
    public List<Posetilac> PosetiociKupili { get; set; } = new List<Posetilac>();
    public List<Posetilac> PosetiociZelja { get; set; } = new List<Posetilac>();

    public string[] ToFields() => new[] {
        CsvConvert.ToText(Id),
        Isbn,
        Naziv,
        Zanr,
        CsvConvert.ToText(GodinaIzdanja),
        CsvConvert.ToText(Cena),
        CsvConvert.ToText(BrojStrana),
        CsvConvert.ToText(Autori),
        CsvConvert.ToText(Izdavac),
        CsvConvert.ToText(PosetiociKupili),
        CsvConvert.ToText(PosetiociZelja)
    };

    public void FromFields(string[] f) {
        Id = CsvConvert.ToInt(f[0]);
        Isbn = f[1];
        Naziv = f[2];
        Zanr = f[3];
        GodinaIzdanja = CsvConvert.ToInt(f[4]);
        Cena = CsvConvert.ToDouble(f[5]);
        BrojStrana = CsvConvert.ToInt(f[6]);
        Autori = CsvConvert.ToRefList<Autor>(f[7]);
        Izdavac = CsvConvert.ToRef<Izdavac>(f[8]);
        PosetiociKupili = CsvConvert.ToRefList<Posetilac>(f[9]);
        PosetiociZelja = CsvConvert.ToRefList<Posetilac>(f[10]);
    }
}
