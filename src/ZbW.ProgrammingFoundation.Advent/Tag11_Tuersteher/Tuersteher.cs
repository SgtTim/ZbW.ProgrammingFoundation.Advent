namespace ZbW.ProgrammingFoundation.Advent.Tag11_Tuersteher;

// ============================================================
// TAG 11 – Der geduldige Türsteher (🧩 Coden | ⭐ Einfach | ~10 Min.)
//
// Fragt so lange nach, bis eine gültige Türchen-Nummer eingegeben ist.
//
// Anforderungen:
//   - do-while mit int.TryParse
//   - Gültig sind 1 bis 24
//   - Meldung "Das ist keine Zahl." oder "Türchen 1 bis 24, bitte."
//   - Eingabe zu Ende (ReadLine liefert null) → NoDoor zurückgeben
// ============================================================

public static class Tuersteher
{
  public const int FirstDoor = 1;
  public const int LastDoor = 24;

  /// <summary>
  ///   Rückgabe, wenn die Eingabe zu Ende ist und keine Nummer mehr kommt.
  /// </summary>
  public const int NoDoor = 0;

  /// <summary>
  ///   Fragt so lange nach, bis eine Zahl von 1 bis 24 eingegeben ist.
  /// </summary>
  /// <returns>Die gültige Türchen-Nummer oder NoDoor, wenn die Eingabe zu Ende ist.</returns>
  public static int ReadDoorNumber()
  {
    int door = NoDoor;
    bool isValid = false;

    do
    {
      Console.Write("Welches Türchen? ");
      string input = Console.ReadLine();

      if (input == null)
      {
        Console.WriteLine("Eingabe beendet");
        return NoDoor;
      }

      if (input == "")
      {
        Console.WriteLine("Eingabe darf nicht leer sein.");
        continue;
      }

      if (!int.TryParse(input, out door))
      {
        Console.WriteLine($"{input} ist keine Zahl.");
        continue;
      }
      if (door < FirstDoor || door > LastDoor)
      {
        Console.WriteLine("Türchen 1 bis 24, bitte.");
        continue;
      }

      isValid = true;

    } while (!isValid);

    return door;
  }

  /// <summary>
  ///   Fragt eine Türchen-Nummer ab und öffnet das Türchen.
  /// </summary>
  public static void Start()
  {
    int door = ReadDoorNumber();
    if (door == NoDoor)
    {
      Console.WriteLine("Kein Türchen geöffnet.");
      return;
    }

    Console.WriteLine($"Türchen {door} geöffnet!");
  }
}
