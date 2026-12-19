namespace ZbW.ProgrammingFoundation.Advent.Tag15_WunschzettelStatistik;

// ============================================================
// TAG 15 – Wunschzettel-Statistik (🧩 Coden | ⭐⭐ Mittel | ~15 Min.)
//
// Summe, Maximum und Durchschnitt von Geschenkpreisen, ohne LINQ.
//
// Anforderungen:
//   - Sum, Max, Average für decimal[]
//   - Überladung Average(int[]) für die Kinderalter
//   - Ausgabe als kleine Tabelle
// ============================================================

public static class WunschzettelStatistik
{
  /// <summary>
  ///   Summiert alle Werte.
  /// </summary>
  public static decimal Sum(decimal[] values)
  {
    decimal summe = 0m;
    foreach (decimal value in values)
    {
      summe += value;
    }
    return summe;
  }

  /// <summary>
  ///   Liefert den grössten Wert.
  /// </summary>
  public static decimal Max(decimal[] values)
  {
    decimal max = decimal.MinValue;
    foreach (decimal value in values)
    {
      if (value > max)
        max = value;
    }
    return max;
  }

  /// <summary>
  ///   Liefert den Durchschnitt von decimal-Werten.
  /// </summary>
  public static decimal Average(decimal[] values)
  {
    return Sum(values) / values.Length;
  }

  /// <summary>
  ///   Liefert den Durchschnitt von int-Werten (Überladung).
  /// </summary>
  public static double Average(int[] values)
  {
    double sum = 0;
    foreach (int value in values)
    {
      sum += value;
    }
    return sum / values.Length;
  }

  /// <summary>
  ///   Gibt die Statistik aus.
  /// </summary>
  public static void Start()
  {
    decimal[] prices = { 24.90m, 189.00m, 12.50m, 79.90m, 45.00m, 61.00m };
    int[] ages = { 6, 9, 11, 4, 12 };

    Console.WriteLine($"{"Anzahl Wünsche", -15}: {prices.Length,6}");
    Console.WriteLine($"{"Summe", -15}: {Sum(prices),6} CHF");
    Console.WriteLine($"{"Teuerster", -15}: {Max(prices),6} CHF");
    Console.WriteLine($"{"Durchschnitt", -15}: {Average(prices),6:F2} CHF");
    Console.WriteLine($"{"Ø Alter", -15}: {Average(ages),6:F2} Jahre");
  }
}
