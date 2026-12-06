// String - 45. Write a C# Sharp program to reverse a given string in uppercase.

namespace StringTask {

  using System.Text.RegularExpressions;

  /// <summary>
  /// Klasa Task3 przyjmuje string od użytkownika, następnie odwraca jego znaki
  /// oraz zamienia wszystkie litery w wielkie (jeśli występują).
  /// </summary>
  /// <exception cref="ArgumentException">Wyłapuje gdy string podany przez użytkownika jest pusty./>
  class Task3 {

    static void Main()
    {

      try
      {
        Console.WriteLine("Prosze podaj oryginalny string:");
        string sentenceInput = Console.ReadLine()!;
        string check = sentenceInput.Trim();

        // regex z https://stackoverflow.com/questions/23000258/regular-expression-for-a-string-that-contains-one-or-more-letters-somewhere-in-i
        var regex = new Regex(@".*[a-zA-Z].*");

        string reversedAndInUppercase = MakeReversedAndInUppercase(sentenceInput);

          //https://learn.microsoft.com/pl-pl/dotnet/api/system.text.regularexpressions.regex.ismatch?view=net-9.0
        if (regex.IsMatch(sentenceInput))
        {
          Console.WriteLine($"Podany string, odwrócony oraz z dużymi literami: {reversedAndInUppercase}");   
        }
        else
        {
          Console.WriteLine($"Podany string, odwrócony: {reversedAndInUppercase}");
        }
      }
      catch (ArgumentException e)
      {
        Console.WriteLine($"Błąd: {e.Message} Podany string nie może być pusty.");
      }

    }

    /// <summary>
    /// Zmienia kolejność znaków w stringu na lustrzane odbicie oraz zamienia wielkość liter na wielkie.
    /// </summary>
    /// <param name="s1">String podany przez użytkownika.</param>
    /// <returns>Odbicie lustrzane wejściowego stringu ze zmienioną wielkością liter na wielkie.</returns>
    internal static string MakeReversedAndInUppercase (string s1)
    {
      if(s1.Length == 0)
      {
          throw new ArgumentException(nameof(s1));
      }
      else
      {
        string result = "";

        for(int i = s1.Length - 1; i >= 0; i--)
        {
          result += s1[i];
        }

        return result.ToUpper();
      }
      
    }

  }
  
}

