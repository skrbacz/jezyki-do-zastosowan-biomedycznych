// Searching and sorting - 11. Write a C# Sharp program to sort a list of elements using the Selection sort algorithm.
// https://www.w3resource.com/csharp-exercises/searching-and-sorting-algorithm/index.php



namespace SearchingAndSortingTask {
  /// <summary>
  /// Klasa Task2 sortuje tablice liczb całkowitych używając Selection sortu. 
  /// </summary>
  /// <exception cref="ArgumentException">Wyłapuje kiedy tablica przekazywana do sortowania jest pusta./>
  class Task2 {
    static void Main(){

      try
      {
        int [] preSort = [2,14,5,1];
        int [] testedTest = SelectionSort(preSort);

        for (int i = 0; i< testedTest.Length; i++)
        {
          Console.Write($"{testedTest[i]} ");
        }
      }
      catch(ArgumentException e)
      {
        Console.WriteLine($"Błąd: {e.Message} Podana tablica nie może być pusta.");
      }
     
  }

  /// <summary>
  /// Sortuje tablice liczb całkowitych za pomocą Selection sort, od najmniejszej wartości do największej.
  /// </summary>
  /// <param name="toSort">Tablica liczb całkowitych do posortowania.</param>
  /// <returns>Posortowana tablica liczb całkowitych.</returns>
  internal static int [] SelectionSort (int [] toSort)
    {
      if (toSort.Length == 0)
      {
        throw new ArgumentException(nameof(toSort));
      }
      else
      {
        for (int i = 0; i < toSort.Length-1; i++)
        {
          bool isSwapped = false;
          for (int j = 0; j < toSort.Length -1 - i; j++)
          {
            int smallestValue = toSort[i..].Min();
            // https://learn.microsoft.com/pl-pl/dotnet/api/system.array.indexof?view=net-9.0
            int smallestIndex= Array.IndexOf(toSort, smallestValue, i);

            if (smallestValue != toSort[i..].Max())
            {
              toSort[smallestIndex]= toSort[j+i];
              toSort[j+i] = smallestValue;
              isSwapped = true;
            }

            if (isSwapped == true)
            {
              break;
            }
          }
        }

        return toSort;
      }
    }
  }
}
