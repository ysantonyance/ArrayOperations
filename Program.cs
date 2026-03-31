using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Starting array processing...\n");

        int size = 10;
        int[] numbers = GenerateArray(size);

        Console.WriteLine("Generated array:");
        Console.WriteLine(string.Join(", ", numbers));
        Console.WriteLine();

        Task<int> minTask = Task.Run(() => FindMin(numbers));
        Task<int> maxTask = Task.Run(() => FindMax(numbers));
        Task<double> avgTask = Task.Run(() => FindAverage(numbers));
        Task<int> sumTask = Task.Run(() => FindSum(numbers));

        await Task.WhenAll(minTask, maxTask, avgTask, sumTask);

        Console.WriteLine("\nFinal results:");

        Console.WriteLine($"Min value: {await minTask}");
        Console.WriteLine($"Max value: {await maxTask}");
        Console.WriteLine($"Average value: {await avgTask:F2}");
        Console.WriteLine($"Sum of elements: {await sumTask}");

        Console.WriteLine("\nProcessing completed.");
    }

    static int[] GenerateArray(int size)
    {
        Random rand = new Random();
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
        {
            arr[i] = rand.Next(1, 100); 
        }

        return arr;
    }

    static int FindMin(int[] arr)
    {
        Task.Delay(1000).Wait();
        Console.WriteLine("Finding minimum...");
        return arr.Min();
    }

    static int FindMax(int[] arr)
    {
        Task.Delay(1200).Wait();
        Console.WriteLine("Finding maximum...");
        return arr.Max();
    }

    static double FindAverage(int[] arr)
    {
        Task.Delay(1500).Wait();
        Console.WriteLine("Calculating average...");
        return arr.Average();
    }

    static int FindSum(int[] arr)
    {
        Task.Delay(800).Wait();
        Console.WriteLine("Calculating sum...");
        return arr.Sum();
    }
}