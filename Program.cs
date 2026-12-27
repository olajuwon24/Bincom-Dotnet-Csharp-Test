using System;

class Program
{
    static void Main()
    {
        // TASK 1: Variables and Data Types

        Console.WriteLine("===== TASK 1 =====");

        string name = "John Doe";
        int age = 25;
        bool isAdmin = true;

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Is Admin: " + isAdmin);


        // TASK 2: Even or Odd

        Console.WriteLine("===== TASK 2 =====");

        Console.Write("Enter an integer: ");

        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int number))
        {
            Console.WriteLine("Invalid integer.");
        }
        else if (number % 2 == 0)
        {
            Console.WriteLine("Even");
        }
        else
        {
            Console.WriteLine("Odd");
        }


        // TASK 3: For Loop

        Console.WriteLine("===== TASK 3 =====");

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }


        // TASK 4: Arrays and Foreach Loop

        Console.WriteLine("===== TASK 4 =====");

        int[] numbers = { 2, 4, 6, 8, 10 };

        int sum = 0;

        foreach (int value in numbers)
        {
            Console.WriteLine(value);

            sum += value;
        }

        Console.WriteLine("Sum: " + sum);


        // TASK 5: Methods

        Console.WriteLine("===== TASK 5 =====");

        Greet("Alice");
    }


    // Greet Method

    static void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }


}