namespace ZbW.ProgrammingFoundation.Advent.Tag13_KaminKnacker;

// ============================================================
// TAG 13 – ⭐ Kamin-Knacker (🧩 Coden | ⭐⭐ Mittel | ~30–40 Min.)
//
// Errate einen dreistelligen Code in höchstens 10 Versuchen.
//
// Anforderungen:
//   - Dreistelliger Zufallscode ("000" bis "999")
//   - CountCorrectDigits wirft ArgumentException bei ungültiger Eingabe
//   - Ungültige Eingaben zählen nicht als Versuch
//   - Maximal 10 Versuche, danach Code verraten
//   - finally gibt "Kamin geschlossen." aus
// ============================================================

public static class KaminKnacker
{
  public const int MaxAttempts = 10;
  public const int CodeLength = 3;

  /// <summary>
  ///   Zählt, wie viele Ziffern an der richtigen Stelle stehen.
  /// </summary>
  /// <param name="code">Der geheime Code (3 Ziffern).</param>
  /// <param name="guess">Der Rateversuch.</param>
  /// <returns>Anzahl richtiger Ziffern an richtiger Stelle (0–3).</returns>
  /// <exception cref="ArgumentException">Wenn guess nicht aus genau 3 Ziffern besteht.</exception>
  public static int CountCorrectDigits(string code, string guess)
  {
    if (String.IsNullOrEmpty(guess) || guess.Length != CodeLength)
      throw new ArgumentException("Bitte genau 3 Ziffern eingeben");

    foreach (char character in guess)
    {
      if (!char.IsDigit(character))
        throw new ArgumentException("Nur Ziffern 0-9 erlaubt.");
    }

    int correctNumbers = 0;
    for (int i = 0; i < CodeLength; i++)
    {
      if (code[i] == guess[i])
        correctNumbers++;
    }

    return correctNumbers;
  }

  /// <summary>
  ///   Zeigt pro Stelle, ob die Ziffer stimmt: "✓" richtig, "·" falsch, z. B. "✓ · ✓".
  /// </summary>
  /// <param name="code">Der geheime Code (3 Ziffern).</param>
  /// <param name="guess">Der bereits geprüfte Rateversuch.</param>
  public static string BuildHint(string code, string guess)
  {
    string hint = "";
    for (int i = 0; i < CodeLength; i++)
    {
      if (code[i] == guess[i])
        hint += "✓ ";
      else
        hint += "· ";
    }

    return hint;
  }

  /// <summary>
  ///   Startet das Spiel Kamin-Knacker.
  /// </summary>
  public static void Start()
  {
    string code = new Random().Next(0, 1000).ToString("D3");
    int attempts = 0;
    bool erraten = false;

    Console.WriteLine("Errate den Kamin-Code. Der Code befindet sich im Bereich von 000 - 999. Du hast 10 versuche.\r\n");

    while (attempts < MaxAttempts && !erraten)
    {
      try
      {
          Console.Write("Zahl: ");
          string input = Console.ReadLine();

          int correctDigits = CountCorrectDigits(code, input);
          string hint = BuildHint(code, input);

          Console.WriteLine(hint + $" ({correctDigits} {(correctDigits == 1 ? "Ziffer" : "Ziffern")} richtig)");

          attempts++;

          if (input == code)
            erraten = true;
      }
      catch (ArgumentException ex)
      {
        Console.WriteLine(ex.Message);
      }
      finally
      {
        Console.WriteLine("Kamin geschlossen.");
      }
    }

    if (erraten)
    {
      Console.WriteLine($"Glückwunsch du hast den Code erraten.");
      Console.WriteLine($"Versuche: {attempts}");
    }
    else
    {
      Console.WriteLine($"Du hast den Code leider nicht erraten. Korrekt wäre {code}");
    }
  }
}
