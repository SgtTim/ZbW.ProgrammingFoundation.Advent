using System.Reflection.Metadata.Ecma335;

namespace ZbW.ProgrammingFoundation.Advent.Tag03_VerwirrterElf;

// ============================================================
// TAG 3 – Der verwirrte Elf (🐞 Bug-Jagd | ⭐ Einfach | ~10 Min.)
//
// Das Programm verteilt Guetzli auf 4 Elfen. Es enthält 4 Fehler.
//
// Anforderungen:
//   - Alle 4 Fehler finden und beheben
//   - Ungültige Eingaben dürfen das Programm nicht abstürzen lassen
//   - Bei 10 Guetzli soll jeder Elf 2.50 Guetzli bekommen
//   - Pro Fehler einen kurzen Kommentar: Was war falsch?
// ============================================================

public static class VerwirrterElf
{
  /// <summary>
  ///   Startet die (fehlerhafte) Guetzli-Verteilung.
  /// </summary>
  public static void Start()
  {
    const int ElfCount = 4;

    // Fehler 1: Bei der Wertzuweisung das "m" vergessen
    decimal pricePerCookie = 0.40m;

    Console.Write("Wie viele Guetzli sind in der Dose? ");
    // Fehler 2: int.Parse stürzt bei einem ungültigen Wert ab. int.TryParse verwenden!
    if (!int.TryParse(Console.ReadLine(), out int cookies))
    {
      Console.WriteLine("Ungültige Eingabe.");
      return;
    }

    // Fehler 3: Bei der Division muss mindestens ein Datentyp als double gecastet werden.
    double cookiesPerElf = (double)cookies / ElfCount;
    decimal totalPrice = cookies * pricePerCookie;

    Console.WriteLine($"Jeder Elf bekommt {cookiesPerElf:F2} Guetzli.");
    Console.WriteLine($"Die Dose ist {totalPrice:F2} CHF wert.");

    bool isNaughty = false;
    // Fehler 4: isNaughty = true ist immer true. Vergleichsoperator == verwenden!
    if (isNaughty == true)
    {
      Console.WriteLine("Rute statt Guetzli!");
    }
    else
    {
      Console.WriteLine("Brav gewesen, guten Appetit!");
    }
  }
}
