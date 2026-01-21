namespace COMP003A.LectureActivity2;

class Program
{
    static void Main(string[] args)
    {
        /* Prompt/read two inputs */
        /* Assume input is valid */
        Console.Write("Enter the first number: ");
        string inA = Console.ReadLine();
        Console.Write("Enter the second number: ");
        string inB = Console.ReadLine();
        
        /* Parse input */
        double a = double.Parse(inA);
        double b = double.Parse(inB);
        
        /* Compute results */
        double sum = a + b;
        double average = (a+b) / 2;
        
        /* Print results (using concatenation) */
        Console.WriteLine("\n(Using concatenation)");
        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Average: " + average);
        
        /* Print results (using interpolation) */
        Console.WriteLine("\n(Using interpolation)");
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Average: {average}");
        
        /* Compare inputs */
        Console.WriteLine("\nComparisons:");
        Console.WriteLine($"{a} == {b}: {a == b}");
        Console.WriteLine($"{a} >= {b}: {a >= b}");
    }
}