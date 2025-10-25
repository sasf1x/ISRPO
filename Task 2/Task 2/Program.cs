using System;

class Program
{
    static void Main()
    {
        // Запрос размерности массива у пользователя
        int rows, columns;
        do
        {
            Console.Write("Введите количество строк (максимум 20): ");
            while (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0 || rows > 20)
            {
                Console.WriteLine("Некорректный ввод. Введите число от 1 до 20.");
            }

            Console.Write("Введите количество столбцов (максимум 20): ");
            while (!int.TryParse(Console.ReadLine(), out columns) || columns <= 0 || columns > 20)
            {
                Console.WriteLine("Некорректный ввод. Введите число от 1 до 20.");
            }

        } while (rows <= 0 || rows > 20 || columns <= 0 || columns > 20);

        // Генерация двумерного массива случайных чисел
        Random random = new Random();
        int[,] array = new int[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                array[i, j] = random.Next(-100, 101); // Случайные числа от -100 до 100
            }
        }

        // Вывод исходного массива
        Console.WriteLine("Исходный массив:");
        Print2DArray(array);

        // Вычисление произведения кратных 5 элементов в каждом столбце
        Console.WriteLine("\nПроизведение элементов, кратных 5, для каждого столбца:");
        for (int j = 0; j < columns; j++)
        {
            int product = 1;
            bool hasMultipleOfFive = false;

            for (int i = 0; i < rows; i++)
            {
                if (array[i, j] % 5 == 0 && array[i, j] != 0) // Исключаем ноль
                {
                    product *= array[i, j];
                    hasMultipleOfFive = true;
                }
            }

            if (hasMultipleOfFive)
            {
                Console.WriteLine($"Столбец {j + 1}: Произведение = {product}");
            }
            else
            {
                Console.WriteLine($"Столбец {j + 1}: Нет элементов, кратных 5.");
            }
        }

        // Вывод измененного массива с окрашиванием элементов кратных 5
        Console.WriteLine("\nМассив с окрашиванием элементов, кратных 5:");
        PrintColored2DArray(array);
    }

    static void Print2DArray(int[,] array)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Console.Write($"{array[i, j],4} ");
            }
            Console.WriteLine();
        }
    }

    static void PrintColored2DArray(int[,] array)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                if (array[i, j] % 5 == 0 && array[i, j] != 0) // Исключаем ноль
                {
                    Console.ForegroundColor = ConsoleColor.Magenta; // Розовый цвет для элементов кратных 5
                    Console.Write($"{array[i, j],4} ");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write($"{array[i, j],4} ");
                }
            }
            Console.WriteLine();
        }
    }
}