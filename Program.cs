namespace Akvelon_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            Console.WriteLine("output string:");
            Console.WriteLine(result.Output);
            Console.WriteLine($"count: {result.Count}");
        }
    }
}
