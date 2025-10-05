using System;

namespace BasicPrograms
{
    // 1. Even or Odd Checker
    class EvenOrOdd
    {
        public static void Run()
        {
            Console.Write("1.Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine(num + " is Even.\n");
            else
                Console.WriteLine(num + " is Odd.\n");
        }
    }

    // 2. Simple Calculator
    class SimpleCalculator
    {
        public static void Run()
        {
            Console.Write("2.Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Choose operation: +  -  *  /");
            char op = char.Parse(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine("Result = " + (num1 + num2) + "\n");
                    break;
                case '-':
                    Console.WriteLine("Result = " + (num1 - num2) + "\n");
                    break;
                case '*':
                    Console.WriteLine("Result = " + (num1 * num2) + "\n");
                    break;
                case '/':
                    if (num2 != 0)
                        Console.WriteLine("Result = " + (num1 / num2) + "\n");
                    else
                        Console.WriteLine("Error! Division by zero.\n");
                    break;
                default:
                    Console.WriteLine("Invalid operation!\n");
                    break;
            }
        }
    }

    // 3. Grade Evaluator
    class GradeEvaluator
    {
        public static void Run()
        {
            Console.Write("3.Enter marks (0–100): ");
            int marks = int.Parse(Console.ReadLine());

            if (marks >= 85)
                Console.WriteLine("Grade: A\n");
            else if (marks >= 70)
                Console.WriteLine("Grade: B\n");
            else if (marks >= 55)
                Console.WriteLine("Grade: C\n");
            else if (marks >= 40)
                Console.WriteLine("Grade: D\n");
            else
                Console.WriteLine("Grade: F\n");
        }
    }

    // 4. Sum of Natural Numbers
    class SumOfNaturalNumbers
    {
        public static void Run()
        {
            Console.Write("4.Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= n; i++)
                sum += i;

            Console.WriteLine("Sum of numbers from 1 to " + n + " = " + sum + "\n");
        }
    }

    // 5. Multiplication Table
    class MultiplicationTable
    {
        public static void Run()
        {
            Console.Write("5.Enter a number for table: ");
            int num = int.Parse(Console.ReadLine());

            Console.WriteLine("Multiplication Table of " + num + ":");
            for (int i = 1; i <= 10; i++)
                Console.WriteLine(num + " x " + i + " = " + (num * i));

            Console.WriteLine();
        }
    }

    // 6. Factorial Calculator
    class FactorialCalculator
    {
        public static void Run()
        {
            Console.Write("6.Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            int fact = 1, i = 1;

            while (i <= n)
            {
                fact *= i;
                i++;
            }

            Console.WriteLine("Factorial of " + n + " = " + fact + "\n");
        }
    }

    // 7. Reverse a Number
    class ReverseNumber
    {
        public static void Run()
        {
            Console.Write("7.Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            int reverse = 0;

            while (num != 0)
            {
                int digit = num % 10;
                reverse = reverse * 10 + digit;
                num /= 10;
            }

            Console.WriteLine("Reversed Number = " + reverse + "\n");
        }
    }

    // 8. Array - Find Maximum and Minimum
    class ArrayMaxMin
    {
        public static void Run()
        {
            int[] arr = new int[5];
            Console.WriteLine("8.Enter 5 integers:");

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("Element " + (i + 1) + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int max = arr[0], min = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
                if (arr[i] < min)
                    min = arr[i];
            }

            Console.WriteLine("Maximum = " + max);
            Console.WriteLine("Minimum = " + min + "\n");
        }
    }

    // 9. Array - Count Even and Odd Numbers
    class CountEvenOdd
    {
        public static void Run()
        {
            int[] arr = new int[5];
            int evenCount = 0, oddCount = 0;

            Console.WriteLine("9.Enter 5 integers:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("Element " + (i + 1) + ": ");
                arr[i] = int.Parse(Console.ReadLine());

                if (arr[i] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            Console.WriteLine("Even numbers: " + evenCount);
            Console.WriteLine("Odd numbers: " + oddCount + "\n");
        }
    }

    // 10. Array - Search Element
    class SearchElement
    {
        public static void Run()
        {
            int[] arr = new int[5];
            Console.WriteLine("10.Enter 5 integers:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("Element " + (i + 1) + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Enter a number to search: ");
            int search = int.Parse(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == search)
                {
                    found = true;
                    break;
                }
            }

            if (found)
                Console.WriteLine(search + " found in the array.\n");
            else
                Console.WriteLine(search + " not found in the array.\n");
        }
    }

    // 🌟 MAIN PROGRAM TO RUN ALL CLASSES
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Running All Programs Sequentially:\n");

            EvenOrOdd.Run();
            SimpleCalculator.Run();
            GradeEvaluator.Run();
            SumOfNaturalNumbers.Run();
            MultiplicationTable.Run();
            FactorialCalculator.Run();
            ReverseNumber.Run();
            ArrayMaxMin.Run();
            CountEvenOdd.Run();
            SearchElement.Run();

            Console.WriteLine("\n All programs executed successfully!");
        }
    }
}