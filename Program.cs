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
        
        /* temporary: print input */
        Console.WriteLine($"a={a}, b={b}");
    }
}