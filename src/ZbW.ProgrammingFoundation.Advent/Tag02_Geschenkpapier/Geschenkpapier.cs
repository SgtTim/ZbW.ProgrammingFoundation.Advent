namespace ZbW.ProgrammingFoundation.Advent.Tag02_Geschenkpapier;

// ============================================================
// TAG 2 – Geschenkpapier-Rechner (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Berechnet den Papierbedarf und den Preis für ein flaches Geschenk.
//
// Anforderungen:
//   - Breite und Höhe in cm mit decimal.TryParse einlesen
//   - Fläche = 2 × Breite × Höhe, plus 20 % Zuschlag
//   - Umrechnen in m² (÷ 10 000)
//   - Preis 0.85 CHF pro m²
//   - Ausgabe mit :F2
// ============================================================

public static class Geschenkpapier
{
  public const decimal PricePerSquareMeter = 0.85m;
  public const decimal SurchargeFactor = 1.2m;
  public const decimal SquareCentimetersPerSquareMeter = 10000m;

  /// <summary>
  ///   Berechnet den Papierbedarf in m² inklusive 20 % Zuschlag.
  /// </summary>
  /// <param name="widthCm">Breite des Geschenks in cm.</param>
  /// <param name="heightCm">Höhe des Geschenks in cm.</param>
  /// <returns>Papierbedarf in m².</returns>
  public static decimal CalculatePaperArea(decimal widthCm, decimal heightCm)
  {
    return (2 * widthCm * heightCm * SurchargeFactor) / SquareCentimetersPerSquareMeter;
  }

  /// <summary>
  ///   Berechnet den Preis für eine Papierfläche.
  /// </summary>
  /// <param name="areaSquareMeters">Fläche in m².</param>
  /// <returns>Preis in CHF.</returns>
  public static decimal CalculatePrice(decimal areaSquareMeters)
  {
    return areaSquareMeters * PricePerSquareMeter;
  }

  /// <summary>
  ///   Startet den Geschenkpapier-Rechner auf der Konsole.
  /// </summary>
  public static void Start()
  {
    Console.Write("Breite in cm: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal widthCm))
    {
      Console.WriteLine("Ungültige Breite.");
      return;
    }

    Console.Write("Höhe in cm: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal heightCm))
    {
      Console.WriteLine("Ungültige Höhe.");
      return;
    }

    decimal area = CalculatePaperArea(widthCm, heightCm);
    decimal price = CalculatePrice(area);

    Console.WriteLine($"Papier: {area:F2} m², Preis: {price:F2} CHF");
  }
}
