namespace ZbW.ProgrammingFoundation.Advent.Retouren_Etappe1;

// ============================================================
// RETOUREN-WERKSTATT, ETAPPE 1 – Retouren erfassen (🧩 Coden | ⭐⭐ Mittel | ~60–90 Min.)
//
// Konsolenmenü zum Erfassen und Anzeigen von Retouren. Stoff Block 01–03, Listen aus Block 05.
//
// Anforderungen:
//   - Menü in einer while-Schleife: 1 = erfassen, 2 = anzeigen, 0 = beenden
//   - Kind und Artikel nicht leer, Preis > 0 (TryParse), Grund per Nummer + switch
//   - Speichern in parallelen Listen
//   - Rückerstattung mit ?: (Broken 100 %, sonst 80 %)
//   - Ungültige Eingaben wiederholen, nie abstürzen
//
// Aufgabe und Details: siehe README.md
// ============================================================

/// <summary>
///   Gründe für eine Retoure.
/// </summary>
///
public enum ReturnReason
{
  WrongSize,
  Duplicate,
  Broken,
  Disliked
}

//public enum Options
//{
//  Beenden,
//  Erfassen,
//  Anzeigen
//}

public static class RetourenEtappe1
{
  //public static List<string> Kind = new();
  //public static List<string> Artikel = new();
  //public static List<decimal> Preis = new();
  //public static List<ReturnReason> Grund = new();
  //static bool running = true;

  public static void Start()
  {
    //do
    //{
    //  PrintOptions();
    //  string userInput = Console.ReadLine();

    //  if (!int.TryParse(userInput, out int userChoice))
    //  {
    //    Console.WriteLine($"{userInput} ist ein ungültiger Wert");
    //    continue;
    //  }

    //  if (userChoice == (int)Options.Beenden)
    //  {
    //    Console.WriteLine("Programm wird beendet.");
    //    running = false;
    //  }
    //  else if (userChoice == (int)Options.Erfassen)
    //  {
    //    bool validating = true;
    //    while (validating)
    //    {
    //      var (kind, artikel, preis, grund) = GetUserInput();
    //      ReturnReason grundToAdd = new();

    //      // Validierung
    //      if (string.IsNullOrEmpty(kind) || string.IsNullOrEmpty(artikel))
    //      {
    //        Console.WriteLine($"{kind} oder {artikel} darf nicht leer oder null sein.");
    //        continue;
    //      }
    //      if (!int.TryParse(grund, out int grundVerifiziert))
    //      {
    //        Console.WriteLine($"{grund} ist ungültig.");
    //        continue;
    //      }
    //      if (!decimal.TryParse(preis, out decimal preisValidiert))
    //      {
    //        Console.WriteLine($"{preis} ist ungültig.");
    //        continue;
    //      }
    //      if (preisValidiert < 0)
    //      {
    //        Console.WriteLine($"{preisValidiert} ist ungültig.");
    //        continue;
    //      }

    //      bool ungültigerGrund = false;
    //      switch (grundVerifiziert)
    //      {
    //        case (int)ReturnReason.WrongSize:
    //          grundToAdd = ReturnReason.WrongSize;
    //          break;
    //        case (int)ReturnReason.Duplicate:
    //          grundToAdd = ReturnReason.Duplicate;
    //          break;
    //        case (int)ReturnReason.Broken:
    //          grundToAdd = ReturnReason.Broken;
    //          break;
    //        case (int)ReturnReason.Disliked:
    //          grundToAdd = ReturnReason.Disliked;
    //          break;
    //        default:
    //          ungültigerGrund = true;
    //          break;
    //      }
    //      if (ungültigerGrund)
    //      {
    //        Console.WriteLine("Ungültiger Grund angegeben.");
    //        continue;
    //      }

    //      Kind.Add(kind);
    //      Artikel.Add(artikel);
    //      Preis.Add(preisValidiert);
    //      Grund.Add(grundToAdd);

    //      validating = false;
    //    }
          
    //  }
    //  else if (userChoice == (int)Options.Anzeigen)
    //  {
    //      ShowItems();
    //  }
    //} while (running);
  }

  //public static void PrintOptions()
  //{
  //  Console.WriteLine("*******Optionen*******");
  //  Console.WriteLine("1 = Retoure Erfassen");
  //  Console.WriteLine("2 = Retoure Anzeigen");
  //  Console.WriteLine("0 = Beenden");
  //  Console.WriteLine("**********************\r\n");
  //}

  //public static void ShowItems()
  //{
  //  for (int i = 0; i < Kind.Count; i++)
  //  {
  //    Console.WriteLine("| Kind | Artikel | Preis | Grund");
  //    Console.WriteLine($"| {Kind[i]} | {Artikel[i]} | {Preis[i]:F2} | {Grund[i]}");
  //  }
  //}

  //public static (string, string, string, string) GetUserInput()
  //{
  //  Console.WriteLine("Gib deinen Namen an:");
  //  string kind = Console.ReadLine();
  //  Console.WriteLine("Gib den Artikel an:");
  //  string artikel = Console.ReadLine();
  //  Console.WriteLine("Gib den Preis an:");
  //  string preis = Console.ReadLine();
  //  Console.WriteLine("Gib den Grund an (Falsche Grösse = 0, Duplikat = 1, Kaputt = 2, Mag ich nicht = 3):");
  //  string grund = Console.ReadLine();
  //  return (kind, artikel, preis, grund);
  //}
}
