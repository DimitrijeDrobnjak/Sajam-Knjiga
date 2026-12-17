using System;
using System.Collections.Generic;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models;

public class Posetilac : IEntity, ICsvRecord {
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
    public DateTime DatumRodjenja { get; set; }
    public Adresa? Adresa { get; set; }
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string BrojClanskeKarte { get; set; } = "";
    public int GodinaClanstva { get; set; }
    public StatusPosetioca Status { get; set; }
    public double ProsecnaOcena { get; set; }
    public List<Kupovina> Kupovine { get; set; } = new List<Kupovina>();
    public List<Knjiga> ListaZelja { get; set; } = new List<Knjiga>();

    public string[] ToFields() => new[] {
        CsvConvert.ToText(Id),
        BrojClanskeKarte,
        Ime,
        Prezime,
        CsvConvert.ToText(DatumRodjenja),
        CsvConvert.ToText(Adresa),
        Telefon,
        Email,
        CsvConvert.ToText(GodinaClanstva),
        Status.ToString(),
        CsvConvert.ToText(ProsecnaOcena),
        CsvConvert.ToText(Kupovine),
        CsvConvert.ToText(ListaZelja)
    };

    public void FromFields(string[] f) {
        Id = CsvConvert.ToInt(f[0]);
        BrojClanskeKarte = f[1];
        Ime = f[2];
        Prezime = f[3];
        DatumRodjenja = CsvConvert.ToDate(f[4]);
        Adresa = CsvConvert.ToRef<Adresa>(f[5]);
        Telefon = f[6];
        Email = f[7];
        GodinaClanstva = CsvConvert.ToInt(f[8]);
        Status = Enum.Parse<StatusPosetioca>(f[9]);
        ProsecnaOcena = CsvConvert.ToDouble(f[10]);
        Kupovine = CsvConvert.ToRefList<Kupovina>(f[11]);
        ListaZelja = CsvConvert.ToRefList<Knjiga>(f[12]);
    }
}
