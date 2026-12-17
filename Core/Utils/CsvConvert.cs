using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Core.Interfaces;

namespace Core.Utils;

// Pretvaranje brojeva, datuma i listi u tekst i nazad, nezavisno od regionalnih podesavanja racunara.
public static class CsvConvert {
    private const string DatumFormat = "yyyy-MM-dd";

    public static string ToText(int value) => value.ToString(CultureInfo.InvariantCulture);

    public static string ToText(double value) => value.ToString(CultureInfo.InvariantCulture);

    public static string ToText(DateTime value) => value.ToString(DatumFormat, CultureInfo.InvariantCulture);

    public static string ToText(IEnumerable<int> values) => string.Join(",", values);

    public static int ToInt(string text) => int.Parse(text, CultureInfo.InvariantCulture);

    public static double ToDouble(string text) => double.Parse(text, CultureInfo.InvariantCulture);

    public static DateTime ToDate(string text) => DateTime.ParseExact(text, DatumFormat, CultureInfo.InvariantCulture);

    // Veza ka drugom entitetu se u fajl upisuje kao njegov Id (0 = nema veze).
    public static string ToText(IEntity? entity) => ToText(entity?.Id ?? 0);

    public static string ToText(IEnumerable<IEntity> entities) => ToText(entities.Select(e => e.Id));

    // Pri citanju se pravi "prazan" objekat koji ima samo Id.
    // Povezivanje.PoveziSve ga posle zameni pravim objektom iz odgovarajuceg DAO-a.
    public static T? ToRef<T>(string text) where T : class, IEntity, new() {
        int id = ToInt(text);
        return id == 0 ? null : new T { Id = id };
    }

    public static List<T> ToRefList<T>(string text) where T : class, IEntity, new() {
        return ToIntList(text).Select(id => new T { Id = id }).ToList();
    }

    public static List<int> ToIntList(string text) {
        if (string.IsNullOrWhiteSpace(text))
            return new List<int>();

        return text.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(ToInt).ToList();
    }
}
