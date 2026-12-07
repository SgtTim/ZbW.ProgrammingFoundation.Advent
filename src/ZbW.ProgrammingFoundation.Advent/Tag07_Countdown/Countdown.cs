namespace ZbW.ProgrammingFoundation.Advent.Tag07_Countdown;

// ============================================================
// TAG 7 – Countdown bis Heiligabend (🧩 Coden | ⭐ Einfach | ~10 Min.)
//
// Gibt die Tage 1 bis 24 aus und markiert Sonntage und Heiligabend.
//
// Anforderungen:
//   - for-Schleife von 1 bis 24
//   - Sonntage (6, 13, 20) mit % erkennen und mit 🕯️ markieren
//   - Tag 24 mit 🎄 markieren
// ============================================================

public static class Countdown
{
  const int MinDay = 1;
  const int MaxDay = 24;
  /// <summary>
  ///   Gibt den Countdown bis Heiligabend aus.
  /// </summary>
  public static void Start()
  {
    for (int i = MinDay; i <= MaxDay; i++)
    {
      string day = $"Tag {i}";
      if (i % 7 == 6)
      {
        day += " 🕯️";
      }
      else if (i == 24)
      {
        day += " 🎄";
      }

      Console.WriteLine(day);
    }
  }
}
