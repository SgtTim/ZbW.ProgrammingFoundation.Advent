namespace ZbW.ProgrammingFoundation.Advent.Tag05_Flugwetter;

// ============================================================
// TAG 5 – Rentier-Flugwetter (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Liefert die Flugfreigabe für den Schlitten je nach Wetter.
//
// Anforderungen:
//   - enum Weather { Clear, Snow, Storm, Fog }
//   - GetClearance mit switch expression
//   - GetFlightInfo hängt bei Nebel mit ?: " – Rudolph vorne!" an
//   - Start gibt alle vier Wetterlagen aus
// ============================================================

/// <summary>
///   Mögliche Wetterlagen am Nordpol.
/// </summary>
public enum Weather
{
  Clear,
  Snow,
  Storm,
  Fog
}

public static class Flugwetter
{
  /// <summary>
  ///   Liefert die Flugfreigabe für eine Wetterlage.
  /// </summary>
  /// <param name="weather">Aktuelle Wetterlage.</param>
  /// <returns>Freigabetext.</returns>
  public static string GetClearance(Weather weather)
  {
    return weather switch
    {
      Weather.Clear => "Start frei",
      Weather.Snow => "Start frei, langsam fliegen",
      Weather.Storm => "Kein Start",
      Weather.Fog => "Start frei"
    };
  }

  /// <summary>
  ///   Liefert die Freigabe plus Zusatzinfo bei Nebel.
  /// </summary>
  /// <param name="weather">Aktuelle Wetterlage.</param>
  /// <returns>Freigabe, bei Nebel mit " – Rudolph vorne!".</returns>
  public static string GetFlightInfo(Weather weather)
  {
    string freigabe = GetClearance(weather);
    freigabe += weather == Weather.Fog ? " - Rudolph vorne" : "";
    return freigabe;
  }

  /// <summary>
  ///   Gibt die Freigabe für alle vier Wetterlagen aus.
  /// </summary>
  public static void Start()
  {
    Console.WriteLine($"{Weather.Clear}: {GetFlightInfo(Weather.Clear)}");
    Console.WriteLine($"{Weather.Fog}: {GetFlightInfo(Weather.Fog)}");
    Console.WriteLine($"{Weather.Snow}: {GetFlightInfo(Weather.Snow)}");
    Console.WriteLine($"{Weather.Storm}: {GetFlightInfo(Weather.Storm)}");
  }
}
