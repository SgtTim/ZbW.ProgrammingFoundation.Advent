namespace ZbW.ProgrammingFoundation.Advent.Tag06_GuetzliBaeckerei;

// ============================================================
// TAG 6 – ⭐ Guetzli-Bäckerei (🧩 Coden | ⭐⭐ Mittel | ~30–40 Min.)
//
// Berechnet Zutaten, Backzeit und Kosten für eine Ladung Guetzli.
//
// Anforderungen:
//   - Sorte über Nummer 1–4 wählen (enum CookieType)
//   - Anzahl Bleche 1–20 einlesen
//   - Mehl, Zucker, Backzeit und Kosten pro Blech mit switch
//   - Mengenrabatt mit if / else if (10+: 15 %, 5+: 10 %, 3+: 5 %)
//   - Alle Eingaben validieren, kein Absturz
// ============================================================

/// <summary>
///   Guetzli-Sorten der Werkstatt.
/// </summary>
public enum CookieType
{
  Mailaenderli,
  Zimtstern,
  Brunsli,
  Spitzbuben
}

public static class GuetzliBaeckerei
{
  /// <summary>
  ///   Liefert den Rabatt in Prozent (0, 5, 10 oder 15) für eine Anzahl Bleche.
  /// </summary>
  /// <param name="sheets">Anzahl Bleche.</param>
  /// <returns>Rabatt in Prozent.</returns>
  public static decimal GetDiscountPercent(int sheets)
  {
    decimal discount = 0m;

    if (sheets >= 10)
    {
      discount = 0.15m;
    }
    else if (sheets >= 5)
    {
      discount = 0.10m;
    }
    else if (sheets >= 3)
    {
      discount = 0.05m;
    }

    return discount;
  }

  /// <summary>
  ///   Startet die Guetzli-Bäckerei auf der Konsole.
  /// </summary>
  public static void Start()
  {
    Console.WriteLine("1: Mailänderli");
    Console.WriteLine("2: Zimtstern");
    Console.WriteLine("3: Brunsli");
    Console.WriteLine("4: Spitzbuben");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
      Console.WriteLine("Ungültige Eingabe. Muss eine Zahl von 1-4 sein.");
      return;
    }
    if (!(choice >=1 && choice <= 4))
    {
      Console.WriteLine("Ungültige Eingabe. Muss eine Zahl von 1-4 sein.");
      return;
    }

    CookieType cookieType = (CookieType)(choice - 1);

    Console.WriteLine("Wieviele Bläche möchtest du? 1-20");

    if (!int.TryParse(Console.ReadLine(), out int sheet))
    {
      Console.WriteLine("Ungültige Eingabe. Muss eine Zahl von 1-20 sein.");
      return;
    }
    if (!(sheet >= 1 && sheet <= 20))
    {
      Console.WriteLine("Ungültige Eingabe. Muss eine Zahl von 1-20 sein.");
      return;
    }

    int flourPerSheet = 0;
    int sugarPerSheet = 0;
    int bakeMinutes = 0;
    decimal costPerSheet = 0m;

    switch (cookieType)
    {
      case CookieType.Mailaenderli:
        flourPerSheet = 250;
        sugarPerSheet = 125;
        bakeMinutes = 10;
        costPerSheet = 4.50m;
        break;

      case CookieType.Zimtstern:
        sugarPerSheet = 200;
        bakeMinutes = 6;
        costPerSheet = 6.20m;
        break;

      case CookieType.Brunsli:
        sugarPerSheet = 250;
        bakeMinutes = 5;
        costPerSheet = 5.80m;
        break;

      case CookieType.Spitzbuben:
        flourPerSheet = 300;
        sugarPerSheet = 100;
        bakeMinutes = 8;
        costPerSheet = 5.10m;
        break;
    }

    int Mehl = flourPerSheet * sheet;
    int Zucker = sugarPerSheet * sheet;
    decimal Kosten = costPerSheet * sheet;

    decimal discount = GetDiscountPercent(sheet);
    decimal KostenRabatt = Kosten - (Kosten * discount);

    Console.WriteLine($"Mehl: {Mehl}g | " +
                      $"Zucker: {Zucker}g | " +
                      $"Zeit: {bakeMinutes} Min. | " +
                      $"Preis: {Kosten:F2} | " +
                      $"Rabatt: {discount * 100:F0}% | " +
                      $"Total: {KostenRabatt:F2}");
  }
}
