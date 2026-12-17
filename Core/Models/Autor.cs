using System;
using System.Collections.Generic;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models;

public class Autor : IEntity, ICsvRecord {
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
    public DateTime DatumRodjenja { get; set; }
    public Adresa? Adresa { get; set; }
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string BrojLicneKarte { get; set; } = "";
    public int GodineIskustva { get; set; }
    public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();

    public string[] ToFields() => new[] {
        CsvConvert.ToText(Id),
        Ime,
        Prezime,
        CsvConvert.ToText(DatumRodjenja),
        CsvConvert.ToText(Adresa),
        Telefon,
        Email,
        BrojLicneKarte,
        CsvConvert.ToText(GodineIskustva),
        CsvConvert.ToText(Knjige)
    };

    public void FromFields(string[] f) {
        Id = CsvConvert.ToInt(f[0]);
        Ime = f[1];
        Prezime = f[2];
        DatumRodjenja = CsvConvert.ToDate(f[3]);
        Adresa = CsvConvert.ToRef<Adresa>(f[4]);
        Telefon = f[5];
        Email = f[6];
        BrojLicneKarte = f[7];
        GodineIskustva = CsvConvert.ToInt(f[8]);
        Knjige = CsvConvert.ToRefList<Knjiga>(f[9]);
    }
}
