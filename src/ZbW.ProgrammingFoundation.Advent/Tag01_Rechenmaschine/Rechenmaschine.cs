namespace ZbW.ProgrammingFoundation.Advent.Tag01_Rechenmaschine;

// ============================================================
// TAG 1 – Die Werkstatt-Rechenmaschine (🔍 Was gibt das aus? | ⭐ Einfach | ~10 Min.)
//
// Ein Elf hat einen Zettel voller Ausdrücke. Was gibt jeder aus?
//
// Anforderungen:
//   - Zuerst von Hand vorhersagen (Kommentar "Vermutung" ausfüllen)
//   - Danach starten (Menü: 1) und vergleichen
//   - Für jede falsche Vermutung: Warum kam etwas anderes heraus?
// ============================================================

public static class Rechenmaschine
{
  /// <summary>
  ///   Gibt die sieben Ausdrücke vom Zettel des Elfen aus.
  /// </summary>
  public static void Start()
  {
    Console.WriteLine("=== Die Werkstatt-Rechenmaschine ===\n");

    // TODO 1: Vermutung eintragen, dann starten und vergleichen.
    Console.WriteLine(17 / 5);                  // Vermutung: 3
    Console.WriteLine(17 % 5);                  // Vermutung: 2
    Console.WriteLine(17 / 5.0);                // Vermutung: 3.4
    Console.WriteLine((double)17 / 5);          // Vermutung: 3.4

    // TODO 2: Hier wird es knifflig – achte auf die Reihenfolge.
    Console.WriteLine("Tag " + 1 + 2);          // Vermutung: 12
    Console.WriteLine($"{1 + 2}");              // Vermutung: 3

    // TODO 3: Welcher Operator wird zuerst ausgewertet?
    Console.WriteLine(true && !false || false); // Vermutung: true

    // TODO 4 (Bonus): Wie bringst du "Tag 3" auf den Bildschirm,
    //                 ohne die Zahlen 1 und 2 zu entfernen?
    Console.WriteLine($"Tag {1 + 2}");
  }
}
