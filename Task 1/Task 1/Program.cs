using System;

class Program
{
    static void Main()
    {
        string input;
        do
        {
            Console.Write("Введите целое положительное многозначное число: ");
            input = Console.ReadLine();
        } while (!IsValidInput(input));

        if (IsHappyNumber(input))
        {
            Console.WriteLine($"{input} - счастливое число.");
        }
        else
        {
            Console.WriteLine($"{input} - не счастливое число.");
        }
    }

    static bool IsHappyNumber(string number)
    {
        int length = number.Length;
        int mid = length / 2;

        // Разделение числа на две половины
        string leftPart = number.Substring(0, mid); // Левая часть
        string rightPart = number.Substring(mid + (length % 2)); // Правая часть начинается сразу после средней цифры

        // Вычисление суммы цифр
        return SumOfDigits(leftPart) == SumOfDigits(rightPart);
    }

    static bool IsValidInput(string input)
    {
        // Проверка на положительное целое число
        return !string.IsNullOrEmpty(input) && IsPositiveInteger(input);
    }

    static bool IsPositiveInteger(string input)
    {
        foreach (char c in input)
        {
            if (!char.IsDigit(c)) // Проверка, состоит ли строка только из цифр
                return false;
        }

        return input.Length > 0 && input[0] != '0'; // Проверка, что строка не пустая и не начинается с '0'
    }

    static int SumOfDigits(string part)
    {
        int sum = 0;

        foreach (char digit in part)
        {
            sum += digit - '0'; // Преобразование символа в соответствующее число
        }

        return sum;
    }
}