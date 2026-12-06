using FunctionTask;
using LinQTask;
using RecursionTask;
using SearchingAndSortingTask;
using StackTask;
using StringTask;
using FileHandlingTask;

namespace tests;

[TestClass]
public sealed class Testy
{

    // Task1 - Stack
    // Sposób testowania stacków zaczerpnięty z Claude
    [TestMethod]
    public void AreThereCommonElements_OneElement_ReturnsExpectedStack()
    {
        Stack<int> first = new Stack<int>();
        first.Push(1);

        Stack<int> second = new Stack<int>();
        second.Push(1);
        
        int [] expected = [1];
        CollectionAssert.AreEqual(expected, Task1.AreThereCommonElements(first,second));
    }

    [TestMethod]
    public void AreThereCommonElements_MultipleElements_SecondStackLonger_ReturnsExpectedStack()
    {
        Stack<int> first = new Stack<int>();
        first.Push(1);
        first.Push(5);
        first.Push(7);
        first.Push(9);


        Stack<int> second = new Stack<int>();
        second.Push(5);
        second.Push(2);
        second.Push(9);
        second.Push(7);
        second.Push(3);
        
        int [] expected = [5,9,7];
        CollectionAssert.AreEqual(expected, Task1.AreThereCommonElements(first,second));
    }

    [TestMethod]
    public void AreThereCommonElements_MultipleElements_FirstStackLonger_ReturnsExpectedStack()
    {
        Stack<int> first = new Stack<int>();
        first.Push(4);
        first.Push(1);
        first.Push(6);
        first.Push(7);
        first.Push(13);
        first.Push(3);

        Stack<int> second = new Stack<int>();
        second.Push(5);
        second.Push(4);
        second.Push(9);
        second.Push(3);
        
        int [] expected = [4,3];
        CollectionAssert.AreEqual(expected, Task1.AreThereCommonElements(first,second));
    }

    [TestMethod]
     public void AreThereCommonElements_One_Stack_Has_Elements_ThrowsArgumentNullException()
    {
        Stack<int> first = new Stack<int>();
        first.Push(1);

        Stack<int> second = new Stack<int>();
        
        Assert.ThrowsExactly<ArgumentNullException>(()=> Task1.AreThereCommonElements(first,second));
    }

    //Task2 - sortowanie
    [TestMethod]
    [DataRow(new int[]{1,10,2,340,12,0},new int[]{0,1,2,10,12,340})]
    [DataRow(new int[]{1,1,55,5,12,2,3,3,33,441,12},new int[]{1, 1, 2, 3, 3, 5, 12, 12, 33, 55, 441})]
    [DataRow(new int[]{1},new int[]{1})]   
    public void SelectionSort_ReturnsExpected(int [] input, int [] expected)
    {
        CollectionAssert.AreEqual(expected,Task2.SelectionSort(input));
    }

    [TestMethod]
    [DataRow(new int[]{})]
    public void SelectionSort_ThrowsArgumentException(int [] input)
    {
        Assert.ThrowsExactly<ArgumentException>(() => Task2.SelectionSort(input));
    }

    //Task3 - string
    [TestMethod]
    [DataRow("j","J")]
    [DataRow("Butterfly","YLFRETTUB")]
    [DataRow("123141!sa","AS!141321")]
    public void MakeReverseAndInUpperCase_ReturnsExpected(string input, string expected)
    {
        Assert.AreEqual(expected,Task3.MakeReversedAndInUppercase(input));
    }

    [TestMethod]
    [DataRow("")]
    public void MakeReverseAndInUpperCase_ThrowsArgumentException(string input)
    {
        Assert.ThrowsExactly<ArgumentException>(() => Task3.MakeReversedAndInUppercase(input));
    }

    //Task4 - funkcja
    [TestMethod]
    [DataRow("-134","134")]
    [DataRow("+3124","3124")]
    public void PrepareForSumOFDigits_ReturnsExpected(string input, string expected)
    {
        Assert.AreEqual(expected,Task4.PrepareForSumOfDigits(input));
    }

    [TestMethod]
    [DataRow("//123a")]
    [DataRow("abc123!1")]
    public void PrepareForSumOFDigits_ThrowsExpected(string input)
    {
        Assert.ThrowsExactly<FormatException>(()=> Task4.PrepareForSumOfDigits(input));
    }


    [TestMethod]
    [DataRow("11110", 4)]
    [DataRow("-2141",8)]
    [DataRow("+912",12)]
    [DataRow("0",0)]
    public void SumOfDigits_ReturnsExpected(string input, int expected)
    {
        string prepared = Task4.PrepareForSumOfDigits(input);
        Assert.AreEqual(expected,Task4.SumOfDigits(prepared));
    }

    //Task5 - rekursja
    [TestMethod]
    [DataRow(0,0)]
    [DataRow(1,1)]
    [DataRow(2,1)]
    [DataRow(9,34)]
    public void FibonacciNumber_ReturnsExpected(int input, int expected)
    {
        Assert.AreEqual(expected,Task5.FibbonaciNumber(input));
    }

    [TestMethod]
    [DataRow(0,new int[]{0})]
    [DataRow(5,new int[]{0,1,1,2,3})]
    [DataRow(10,new int[]{0,1,1,2,3,5,8,13,21,34})]
    public void FibonacciNumberArray_ReturnsExpected(int input, int[] expected)
    {
        CollectionAssert.AreEqual(expected,Task5.FibbonaciNumberArray(input));
    }

    //Task6 - LinQ
    [TestMethod]
    public void SortingByLengthAndNameAscending_Lowercase_ReturnsExpected()
    {
        string [] input = ["a", "b", "abc", "ba"];
        List<string> result = Task6.SortingByLengthAndNameAscending(input);
        string [] expected = ["a", "b", "ba", "abc"];

        CollectionAssert.AreEqual(expected,result);
    }

    [TestMethod]
    public void SortingByLengthAndNameAscending_Uppercase_ReturnsExpected()
    {
        string [] input = ["A", "B", "ABCD", "ABC","BCDE"];
        List<string> result = Task6.SortingByLengthAndNameAscending(input);
        string [] expected = ["A", "B", "ABC", "ABCD","BCDE"];

        CollectionAssert.AreEqual(expected,result);
    }

    [TestMethod]
    public void SortingByLengthAndNameAscending_Numbers_ReturnsExpected()
    {
        string [] input = ["1", "5", "65", "100","11"];
        List<string> result = Task6.SortingByLengthAndNameAscending(input);
        string [] expected = ["1", "5", "11", "65","100"];

        CollectionAssert.AreEqual(expected,result);
    }

    [TestMethod]
    public void SortingByLengthAndNameAscending_Symbols_ReturnsExpected()
    {
        string [] input = ["./,",",", ".", ",.", ".,",".,/"];
        List<string> result = Task6.SortingByLengthAndNameAscending(input);
        string [] expected = [",", ".", ",.", ".,",".,/","./,"];

        CollectionAssert.AreEqual(expected,result);
    }

    
    [TestMethod]
    [DataRow(new string[]{})]
    public void SortingByLengthAndNameAscending_ThrowsArgumentException(string [] input)
    {
        Assert.ThrowsExactly<ArgumentException>(()=> Task6.SortingByLengthAndNameAscending(input));
    }
}
