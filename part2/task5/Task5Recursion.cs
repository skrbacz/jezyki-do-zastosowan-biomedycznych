// Recursion - 10. Write a program in C# Sharp to find the Fibonacci numbers for a series of n numbers using recursion.
// https://www.w3resource.com/csharp-exercises/recursion/index.php

namespace RecursionTask {


  /// <summary>
  /// Klasa Task5 przyjmuje od użytkownika jaką ilość początkowych wyrazów ciągu Fibonacciego
  /// chciałby uzyskać, a następnie za pomocą rekursji wyznacza te wyrazy.
  /// Zostają one umieszczone w tablicy, a następnie wyświetlone w konsoli.
  /// </summary>
  /// <exception cref="ArgumentException">Wyłapuje gdy podana przez użytkownika liczba całkowita nie jest dodatnia./>
  /// <exception cref="FormatException">Wyłapuje gdy podana przez użytkownika liczba nie jest całkowita./>
  class Task5 {

    static void Main()
    {

      try
      {
        Console.Write("Podaj ile początkowych wyrazów ciągu Fibonacciego chcesz uzyskać: ");
        int input = Int32.Parse(Console.ReadLine()!);
        if (input < 0)
        {
          throw new ArgumentException(nameof(input)); 
        }

        int [] result = FibbonaciNumberArray(input);

        for (int i = 0; i <= result.Length-1; i++)
        {
          Console.Write($"{result[i]} ");
        }
      }
      catch (FormatException e)
      {
        Console.WriteLine($"Błąd: {e.Message} Proszę podaj liczbę calkowitą.");
      }
      catch (ArgumentException e1)
      {
        Console.WriteLine($"Błąd {e1.Message} Podana liczba musi być dodatnia.");
      }
      
    }

    /// <summary>
    /// Tworzy tablice z pierwszymi n wyrazami ciągu Fibonacciego wyznaczonymi za pomocą funkcji FibbonacciNumber.
    /// </summary>
    /// <param name="n">Liczba wyrazów oraz długość tablicy.</param>
    /// <returns>Tablica z pierwszymy -n wyrazami ciągu Fibonacciego.</returns>
    internal static int [] FibbonaciNumberArray (int n)
    {
      if(n == 0)
      {
        return [0];
      }
      else
      {
        int [] packedArray = new int [n];
        for (int i = 0; i <= n-1; i++)
        {
          packedArray[i] = FibbonaciNumber(i);
         }
        return packedArray;
      }
      
    }


    /// <summary>
    /// Zwraca n-ty wyraz ciągu Fibbonaciego.
    /// </summary>
    /// <param name="n">Indeks wyrazu ciągu Fibonacciego.</param>
    /// <returns>N-ty wyraz ciągu Fibonacciego.</returns>
    // zasady oraz wzór: https://pl.wikipedia.org/wiki/Ciąg_Fibonacciego
    internal static int FibbonaciNumber (int n)
    {
      if (n == 0)
      {
        return 0;
      }
      else if (n == 1)
      {
        return 1;
      }
      {
         return FibbonaciNumber(n-1) + FibbonaciNumber(n-2);
      }
    }

  }
}
