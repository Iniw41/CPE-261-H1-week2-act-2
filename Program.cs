internal class Program
{
    private static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("How many numbers would you like to store in an array? ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                int[] arr = new int[n];
                while (true)
                {
                    Console.WriteLine($"\nInput {n} elements in the array:");
                    for (int i = 0; i < n; i++)
                    {
                        Console.Write($"Element {i + 1}: ");
                        if (!int.TryParse(Console.ReadLine(), out arr[i]))
                        {
                            Console.WriteLine("Invalid input. Please enter an integer.");
                            i--; // Decrement i to repeat this iteration
                            continue;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    Console.Write("\nElements of the array: ");
                    foreach (int num in arr)
                    {
                        Console.Write($"{num}   ");
                    }
                    float sum = 0;
                    float average = 0;
                    foreach (int num in arr)
                    {
                        sum += num;
                    }
                    average = sum / n;
                    Console.WriteLine($"\nsum = {sum}");
                    Console.WriteLine($"\naverage = {average}");
                    break;
                }
                break;
            }
            else
            {
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }
    }
}
