
public class Program
{
    public static void Main()
    {
        Console.WriteLine("give me a number ");
        int number = int.Parse(Console.ReadLine());
        if (number.IsEven())
        {
            Console.WriteLine($"the number {number} is even");
        }
        else
        {
            Console.WriteLine($"the number {number} is odd");
        }

    }
}
    public static class Extension
    {
        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }
    }
