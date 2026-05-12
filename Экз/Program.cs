using System;

class Program
{
    static void Main()
    {
      
        int[] arr = { 5, 7, -2, 10, 4, 3, 21, 0, 15, 8 };

        int max = arr[0];      
        int maxIndex = 0;      

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
                maxIndex = i;
            }
        }

        Console.WriteLine($"Максимальный элемент: {max}");
        Console.WriteLine($"Его индекс: {maxIndex}");
    }
}