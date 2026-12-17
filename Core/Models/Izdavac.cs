using System.Collections.Generic;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models;

public class Izdavac : IEntity, ICsvRecord {
    public int Id { get; set; }
    public string Sifra { get; set; } = "";
    public string Naziv { get; set; } = "";
    public Autor? Sef { get; set; } // autor sa najmanje 5 godina iskustva
    public List<Autor> Autori { get; set; } = new List<Autor>();
    public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();

    public string[] ToFields() => new[] {
        CsvConvert.ToText(Id),
        Sifra,
        Naziv,
        CsvConvert.ToText(Sef),
        CsvConvert.ToText(Autori),
        CsvConvert.ToText(Knjige)
    };

    public void FromFields(string[] f) {
        Id = CsvConvert.ToInt(f[0]);
        Sifra = f[1];
        Naziv = f[2];
        Sef = CsvConvert.ToRef<Autor>(f[3]);
        Autori = CsvConvert.ToRefList<Autor>(f[4]);
        Knjige = CsvConvert.ToRefList<Knjiga>(f[5]);
    }
}
