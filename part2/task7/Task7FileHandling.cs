// File handling - 8. Write a program in C# Sharp to append some text to an existing file.
// https://www.w3resource.com/csharp-exercises/file-handling/index.php


namespace FileHandlingTask {
  
  /// <summary>
  ///  Klasa Task7 dodaje dodatkową linie tekstu do istnejącego pliku.
  /// </summary>
  /// <exception cref="FileNotFoundException"> Zostaje wywołany gdy plik, do którego użytkownik chce dodać dodatkową linijkę nie istnieje. />
  class Task7 {

    static void Main()
    {
      try
      {
         //https://learn.microsoft.com/en-us/dotnet/api/system.io.file?view=net-9.0
      string filePath = @"D:\Programming\magisterka\sem2\jpdzb\c#\part2\task7\mytest.txt";
      if (filePath.Length == 0)
      {
        throw new FileNotFoundException(nameof(filePath));
      }

      Console.WriteLine("Zawartośc pliku mytest.txt:");
      using (StreamReader sr = File.OpenText(filePath))
      {
        string line;
        while((line = sr.ReadLine()!) != null)
        {
          Console.WriteLine(line);
        }
      }

      string newLastLine = "This is the line appended at last line.";
      AddSomeText(filePath,newLastLine);
      }
      catch (FileNotFoundException e)
      {
        Console.WriteLine($"Błąd: {e.Message} Plik nie istnieje, sprawdź ścieżkę.");  
      }
   } 


    /// <summary>
    /// Dodaje jedną linijkę tekstu do istniejącego wcześniej pliku.
    /// </summary>
    /// <param name="filePath">Ścieżka istniejącego pliku</param>
    /// <param name="toBeAdded">Jedna linujka tekstu do dodania</param>
    internal static void AddSomeText(string filePath, string toBeAdded)
    {
      using (StreamWriter sw = File.AppendText(filePath))
      {
        sw.WriteLine($" {toBeAdded}");
      }
      Console.WriteLine("Nowa zawartośc pliku mytest.txt:");
      
      using (StreamReader sr = File.OpenText(filePath))
      {
        string line;
        while((line = sr.ReadLine()!) != null)
        {
          Console.WriteLine(line);
        }
      } 
    }
  }
}
