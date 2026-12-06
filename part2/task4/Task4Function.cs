// Function - 10. Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
// https://www.w3resource.com/csharp-exercises/function/index.php

using System.Text.RegularExpressions;

namespace FunctionTask {
  /// <summary>
  /// Klasa Task4 przyjmuje od użytkownika liczbę całkowitą i wyświetla w konsoli sume jej cyfr.
  /// </summary>
  /// <exception cref="FormatException"> Zabezpiecza aby wejściowa liczba była w poprawnym formacie./>
  /// <exeption cref="Exception">Wyłapuje gdy w podanej liczbie znajduję się wiecej niż jeden znak "+" lub "-", bądź zupełnie inny znak niż powinien się tam znajdować./>
  class Task4 {

    static void Main()
    {
      try
      {
        Console.WriteLine("Podaj liczbę całkowitą aby poznać sume jej cyfr:");
        string input = Console.ReadLine()!;
        if (input.Length == 0)
        {
          throw new ArgumentException(nameof(input));
        }

        string prepared= PrepareForSumOfDigits(input);
        int result = SumOfDigits(prepared);
        Console.WriteLine($"Suma cyfr liczby {input} to: {result}");
      }
      catch (ArgumentException e)
      {
        Console.WriteLine($"Błąd: {e.Message} Wartość wejściowa nie może być pusta.");
      }
      catch (FormatException e1)
      {
        Console.WriteLine($"Błąd: {e1.Message} Wartość wejściowa powinna składać sie tylko z cyfr, bądź jednego znaku  +/- poprzedzającego cyfry.");
      }      
    } 


    /// <summary>
    /// Przygotowuje string dla funkcji SumOfDigits poprzez zamienienie znaku "+" bądź "-" na białe znaki.
    /// </summary>
    /// <param name="i">Surowy string podany przez użytkownika przed obróbką.</param>
    /// <returns> String bez białych znaków składający się z absolutnej wartości liczby podanej przez użytkownika.</returns>
    /// <exception cref="FormatException">WYyłapuje jesli podany string przez użytkownika nie posiada liczby./>
    internal static string PrepareForSumOfDigits(string input)
    {
      // regex stworzony za pomocą Claude
      var regex = new Regex(@"^[+-]?[0-9]+$");
      
      //https://learn.microsoft.com/pl-pl/dotnet/api/system.text.regularexpressions.regex.ismatch?view=net-8.0
      if(regex.IsMatch(input))
      { 
        string result="";
        foreach(char number in input)
        {
          if (number.Equals('-'))
          {
            result+=" ";
          }
          else if (number.Equals('+'))
          {
            result+=" ";
          }
          else
          {
            result+= number;
          }
        }
        return result.Trim();
      }
      else
      {
        throw new FormatException(nameof(input));
      }
    }


    /// <summary>
    /// Sumuje cyfry zawarte w liczbie podajnej przez użytkownika.
    /// </summary>
    /// <param name="i">Odpowiednio przygotowany string zawierający cyfry.</param>
    /// <returns>Suma cyfr zawartych w liczbie podanej przez użytkownika.</returns>
    internal static int SumOfDigits(string i)
    {
      int result = 0;

      foreach (char number in i){
        result += Int32.Parse(number.ToString());
      }
      
      return result;
    }
  }
}
