namespace ZbW.ProgrammingFoundation.Advent.Tag09_Tannenbaum;

// ============================================================
// TAG 9 – Tannenbaum in der Konsole (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Zeichnet einen Baum aus Sternchen mit Stamm.
//
// Anforderungen:
//   - Höhe 3–15 mit TryParse einlesen
//   - Verschachtelte Schleifen: Leerzeichen, dann Sterne
//   - Stamm "|" mittig unter dem Baum
//   - Bonus: Mit Random wird etwa jeder fünfte * zu einem o
// ============================================================

public static class Tannenbaum
{
  /// <summary>
  ///   Zeichnet einen Tannenbaum auf der Konsole.
  /// </summary>
  /// <param name="height">Anzahl Zeilen der Krone.</param>
  public static void DrawTree(int height)
  {
    for (int row = 0; row < height; row++)
    {
      for (int spaces = 0; spaces < (height - row - 1); spaces++)
      {
        Console.Write(" ");
      }
      for (int stars = 0; stars < (2 * row + 1); stars++)
      {
        Console.Write("*");
      }
      Console.WriteLine();
    }

    for (int i = 0; i < (height - 1); i++)
    {
      Console.Write(" ");
    }
    Console.Write("|");

    // BONUS: Ein Random-Objekt VOR den Schleifen erzeugen,
    //        in der Sternschleife mit random.Next(5) == 0 ein "o" statt "*" ausgeben.
  }

  /// <summary>
  ///   Liest die Höhe ein und zeichnet den Baum.
  /// </summary>
  public static void Start()
  {
    Console.WriteLine("Gib deine gewünschte Höhe ein. Gültig 3 - 15");
    Console.Write("Höhe: ");
    string input = Console.ReadLine();

    if (String.IsNullOrEmpty(input))
    {
      Console.WriteLine("Ungültige Eingabe. Gültig ist eine Zahl von 3 - 15");
      return;
    }
    if (!int.TryParse(input, out int height))
    {
      Console.WriteLine($"Ungültige Eingabe: {input}. Gültig ist eine Zahl von 3 - 15");
      return;
    }
    if (height < 3 || height > 15)
    {
      Console.WriteLine($"Ungültige Höhe: {height}. Gültig ist eine Zahl vonm 3 - 15");
      return;
    }

    DrawTree(height);
  }
}
