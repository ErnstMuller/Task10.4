using System;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        Console.WriteLine("Количество смен знака в последовательности");
        Console.WriteLine("Введите последовательность целых чисел (0 - конец ввода):");

        List<int> numbers = new List<int>();
        int number;

        do
        {
            Console.Write("Введите число: ");
            number = int.Parse(Console.ReadLine());
            if (number != 0)
                numbers.Add(number);
        } while (number != 0);

        if (numbers.Count < 2)
        {
            Console.WriteLine("Последовательность слишком короткая");
            return;
        }

        int signChanges = 0;
        int previousSign = Math.Sign(numbers[0]);

        for (int i = 1; i < numbers.Count; i++)
        {
            int currentSign = Math.Sign(numbers[i]);
            if (currentSign != previousSign && currentSign != 0 && previousSign != 0)
            {
                signChanges++;
                previousSign = currentSign;
            }
        }

        Console.WriteLine($"Количество смен знака: {signChanges}");

        Console.Write("Последовательность: ");
        foreach (var num in numbers)
        {
            Console.Write($"{num} ");
        }
        Console.WriteLine();
    }
}