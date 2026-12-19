using System.Data.Common;

namespace ZbW.ProgrammingFoundation.Advent.Tag16_KalenderRaster;

// ============================================================
// TAG 16 – Das Kalender-Raster (🧩 Coden | ⭐⭐ Mittel | ~20 Min.)
//
// Füllt ein 4×6-Raster mit 1–24, mischt es und gibt es aus.
//
// Anforderungen:
//   - int[4, 6] der Reihe nach mit 1–24 füllen
//   - Mischen mit dem Tausch-Verfahren (100 zufällige Vertauschungen)
//   - Raster mit fester Breite ausgeben
//   - Bonus: IsValid prüft, ob jede Zahl genau einmal vorkommt
// ============================================================

public static class KalenderRaster
{
  public const int Rows = 4;
  public const int Columns = 6;
  public const int SwapCount = 100;

  /// <summary>
  ///   Erstellt ein Raster mit den Zahlen 1 bis 24 in aufsteigender Reihenfolge.
  /// </summary>
  public static int[,] CreateGrid()
  {
    int[,] localGrid = new int[Rows, Columns];
    int day = 1;

    for (int row = 0; row < Rows; row++)
    {
      for (int column = 0; column < Columns; column++)
      {
        localGrid[row, column] = day++;
      }
    }

    return localGrid;
  }

  /// <summary>
  ///   Mischt das Raster durch zufälliges Vertauschen von Positionen.
  /// </summary>
  public static void Shuffle(int[,] grid, Random random)
  {
    for (int i = 0; i < SwapCount; i++)
    {
      int randomRow1 = random.Next(0, Rows);
      int randomRow2 = random.Next(0, Rows);
      int randomColumn1 = random.Next(0, Columns);
      int randomColumn2 = random.Next(0, Columns);

      int placeholder = grid[randomRow1, randomColumn1];
      grid[randomRow1, randomColumn1] = grid[randomRow2, randomColumn2];
      grid[randomRow2, randomColumn2] = placeholder;
    }
  }

  /// <summary>
  ///   Gibt das Raster zeilenweise aus.
  /// </summary>
  public static void PrintGrid(int[,] grid)
  {
    Console.WriteLine("====Ausgabe Advenstkalender====");
    for (int row = 0; row < Rows; row++)
    {
      for (int column = 0; column < Columns; column++)
      {
        Console.Write($"[{grid[row, column],2}]");
      }
      Console.WriteLine();
    }
  }

  /// <summary>
  ///   Bonus: Prüft, ob jede Zahl von 1 bis 24 genau einmal vorkommt.
  /// </summary>
  public static bool IsValid(int[,] grid)
  {
    int max = grid.GetLength(0) * grid.GetLength(1);

    bool[] seen = new bool[max + 1];

    foreach (int value in grid)
    {
      if (value < 1 || value > max || seen[value])
      {
        return false;
      }

      seen[value] = true;
    }

    return true;
  }

  /// <summary>
  ///   Erstellt, mischt und zeigt das Kalender-Raster.
  /// </summary>
  public static void Start()
  {
    // Hinweis: CreateGrid, Shuffle, PrintGrid und (Bonus) IsValid nacheinander aufrufen.
    Random random = new();

    int[,] grid = CreateGrid();
    Shuffle(grid, random);
    PrintGrid(grid);
  }
}
