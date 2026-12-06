// LinQ - 28. Write a program in C# Sharp to display the list of items in the array according to the length of the string then by name in ascending order.
// https://www.w3resource.com/csharp-exercises/linq/index.php


namespace LinQTask {
  /// <summary>
  /// Klasa Task6 sortuję tablice stringów najpiew po długości wyrazów -> rosnąco, 
  /// a następnie po nazwach wyrazów również rosnąco.
  /// </summary>
  /// <exception cref="ArgumentException">Wyłapuje gdy wejściowa tablica stringów jest pusta./>
  class Task6 {

    static void Main()
    {
      try
      {
        string [] cities = ["WALBRZYCH", "LODZ", "BIELSKO-BIALA", "POZNAN", "TYCHY",
                            "BYDGOSZCZ", "KRAKOW", "BIALYSTOK", "WROCLAW"];

        List<string> result = SortingByLengthAndNameAscending(cities);

        foreach(string city in result)
        {
        Console.WriteLine(city);
        }
      }
      catch (ArgumentException e)
      {
        Console.WriteLine($"Błąd: {e.Message} Tablica wejściowa nie może być pusta");
      }
      
      
    } 

    /// <summary>
    /// Tworzy liste stringów z wynikiem wyszukiwania, które sortuje po długości wyrazu rosnąco, 
    /// a następnie po nazwach wyrazów również rosnąco.  
    /// </summary>
    /// <param name="input">Tablica stringów do posortowania.</param>
    /// <returns>Lista stringów posortowana wedle założeń.</returns>
    internal static List<string> SortingByLengthAndNameAscending (string [] input)
    {
      if (input.Length == 0)
      {
          // https://learn.microsoft.com/pl-pl/dotnet/api/system.argumentexception?view=net-11.0
          throw new ArgumentException(nameof(input));
      }
      else
      {
        List<string> inputAfterManipulation = new List<string>();
        var manipulation = from i in input
                           orderby i.Length ascending, i ascending
                           select i;
    
        foreach(string i in manipulation)
        {
          inputAfterManipulation.Add(i);
        }
        return inputAfterManipulation;
      }     
    }
  }
}
