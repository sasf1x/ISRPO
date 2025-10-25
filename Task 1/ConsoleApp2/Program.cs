using System;

class Program
{
    static void Main(string[] args)
    {
        int num1, num2, num3;

        Console.WriteLine("Введите три целых числа");

        // Ввод первого числа
        num1 = GetValidInteger("Введите первое число: ");

        // Ввод второго числа
        num2 = GetValidInteger("Введите второе число: ");

        // Ввод третьего числа
        num3 = GetValidInteger("Введите третье число: ");

        Console.Clear(); // Очищаем консоль для лучшего отображения

        // Вывод первого числа в левом верхнем углу
        PrintColored(num1);
        Console.WriteLine();

        // Вычисляем центр экрана для второго числа
        int consoleWidth = Console.WindowWidth;
        int consoleHeight = Console.WindowHeight;

        string num2Str = num2.ToString();
        int spaces = (consoleWidth - num2Str.Length) / 2; // Учитываем длину второго числа

        // Вычисляем количество строк для пропуска, чтобы вывести второе число по центру по высоте
        int linesToSkip = (consoleHeight - 3) / 2; // -3 для учета первого числа и третьего числа

        // Пропускаем строки
        for (int i = 0; i < linesToSkip; i++)
        {
            Console.WriteLine();
        }

        Console.Write(new string(' ', spaces)); // Пробелы перед выводом второго числа
        PrintColored(num2);
        Console.WriteLine();

        // Вывод третьего числа в правом нижнем углу
        Console.SetCursorPosition(consoleWidth - 1 - num3.ToString().Length, consoleHeight - 2); // Устанавливаем курсор в правый нижний угол
        PrintColored(num3);
    }

    // Метод для получения корректного целого числа
    static int GetValidInteger(string prompt)
    {
        int number;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out number))
            {
                return number; // Возвращаем корректное число
            }
            else
            {
                Console.WriteLine("Вы ввели некорректное число (число не должно быть дробным, например 3.14), " +
                    "введите целое число, без использования букв, специальных знаков+ и других различных символов");
            }
        }
    }

    static void PrintColored(int num)
    {
        if (num > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(num);
            Console.ResetColor();
        }
        else if (num < 0)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(num);
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(num);
            Console.ResetColor();
        }
    }
}