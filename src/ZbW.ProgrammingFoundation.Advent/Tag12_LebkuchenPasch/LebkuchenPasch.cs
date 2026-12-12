namespace ZbW.ProgrammingFoundation.Advent.Tag12_LebkuchenPasch;

// ============================================================
// TAG 12 – Lebkuchen-Pasch (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Simuliert, wie viele Würfe man im Schnitt für einen Pasch braucht.
//
// Anforderungen:
//   - Zwei Würfel (1–6) werfen, bis ein Pasch fällt; Würfe zählen
//   - 1000 Spiele simulieren
//   - Durchschnitt mit :F2 ausgeben (erwartet: etwa 6)
// ============================================================

public static class LebkuchenPasch
{
  public const int Games = 1000;

  /// <summary>
  ///   Würfelt mit zwei Würfeln, bis ein Pasch fällt.
  /// </summary>
  /// <param name="random">Zufallsgenerator, der für alle Spiele verwendet wird.</param>
  /// <returns>Anzahl Würfe bis zum Pasch.</returns>
  public static int RollUntilDouble(Random random)
  {
    int countThrows = 0;
    bool isEqual = false;

    do
    {
      int dice1 = random.Next(1, 7);
      int dice2 = random.Next(1, 7);
      countThrows++;

      if (dice1 == dice2)
      {
        isEqual = true;
      }

    } while (!isEqual);

    return countThrows;
  }

  /// <summary>
  ///   Simuliert 1000 Spiele und gibt den Durchschnitt aus.
  /// </summary>
  public static void Start()
  {
    Random random = new();
    int total = 0;

    for (int game = 0; game < Games; game++)
    {
      total += RollUntilDouble(random);
    }

    Console.WriteLine($"Durchschnittliche Würfe bis Pasch: {(double)total / Games:F2}");
  }
}
