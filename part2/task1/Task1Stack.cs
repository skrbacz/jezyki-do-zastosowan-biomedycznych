// Stack - 20. Write a C# program that implements a stack and finds common elements between two stacks. 
// https://www.w3resource.com/csharp-exercises/stack/index.php


namespace StackTask {
  /// <summary>
  /// Klasa Task1 sprawdza czy dwa Stacki liczb całkowitych posiadają wspólne elementy, jeśli tak to wyświetla je w konsoli.
  /// </summary>
  class Task1 {

    static void Main()
    {
      
      Stack<int> s1 = new Stack<int>();
      Stack<int> s2 = new Stack<int>();

      s1.Push(1);
      s1.Push(5);
      s1.Push(7);
      s1.Push(9);

      s2.Push(4);
      s2.Push(9);
      s2.Push(1);
      s2.Push(5);

      try
      {
        Stack<int> result = AreThereCommonElements(s1,s2); 

        if (result.Count == 1)
        {
          Console.WriteLine($"Jest {result.Count} wspólny element, o to on:");
        }else if (result.Count == 2)
        {
          Console.WriteLine($"Są {result.Count} wspólne elementy, o to one:");
        }else
        {
          Console.WriteLine($"Jest {result.Count} wspólnych elementów, o to one:");
        }

        foreach (int number in result)
        {  
          Console.WriteLine(number);
        }
      }
      catch (ArgumentNullException e)
      {
        Console.Write($"Błąd: {e.Message}");
      }
    

    } 

    /// <summary>
    /// Sprawdza czy istnieją wspólne elementy między dwoma stackami liczb całkowitych.
    /// </summary>
    /// <param name="s1"> Pierwszy stack liczb całkowitych.</param>
    /// <param name="s2"> Drugi stack liczb całkowitych.</param>
    /// <returns> Stack wspólnych elementów między dwoma stackami liczb całkowitych.</returns>
    /// <exception cref="ArgumentNullException"> Wywołany jeśli s1 bądź s2 nie posiada wartości.</exception>
    internal static Stack<int> AreThereCommonElements(Stack<int> s1 , Stack<int> s2)
    {
      Stack<int> commonElements = new Stack<int>();


      if (s1.Count == 0)
      {

        // https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-11.0
        throw new ArgumentNullException(nameof(s1), "Podany stack nie może być pusty!");

      }else if (s2.Count == 0){

        throw new ArgumentNullException(nameof(s2), "Podany stack nie może być pusty!");

      }

      if (s1.Count < s2.Count)
      {
        // https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable.getenumerator?view=net-10.0
        foreach(int number in s2)
        {
          if (s1.Contains(number) == true)
            {
            commonElements.Push(number);
            }
          else
          {
            continue;
          }
        }
      }
      else
      {
        foreach(int number in s1)
        {
          if (s2.Contains(number) == true)
            {
            commonElements.Push(number);
            }
          else
          {
            continue;
          }
        }
      }
      

      return commonElements;
    }
  
  }
}
