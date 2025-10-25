using System;

class Program
{
    static void Main()
    {
        // Запрос размера массива у пользователя с ограничением
        int size;
        do
        {
            Console.Write("Введите размер массива (от 1 до 30): ");
            string input = Console.ReadLine();

            // Проверка на корректность ввода
            if (!int.TryParse(input, out size) || size > 30 || size <= 0)
            {
                Console.WriteLine("Некорректный ввод. Размер массива должен быть числом от 1 до 30.");
            }
        } while (size > 30 || size <= 0);

        // Генерация массива случайных чисел
        Random random = new Random();
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
        {
            array[i] = random.Next(-100, 101); // Случайные числа от -100 до 100
        }

        // Вывод исходного массива
        Console.WriteLine("Исходный массив:");
        PrintArray(array);

        // Поиск минимального и максимального элементов
        int minIndex = 0, maxIndex = 0;
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] < array[minIndex])
            {
                minIndex = i;
            }
            if (array[i] > array[maxIndex])
            {
                maxIndex = i;
            }
        }

        // Проверка, что минимальный элемент стоит раньше максимального
        if (minIndex < maxIndex)
        {
            // Меняем местами минимальный и максимальный элементы
            int temp = array[minIndex];
            array[minIndex] = array[maxIndex];
            array[maxIndex] = temp;
        }

        // Вывод измененного массива с окрашиванием
        Console.WriteLine("Измененный массив:");
        PrintColoredArray(array, minIndex, maxIndex);
    }

    static void PrintArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write($"{array[i],4} ");
        }
        Console.WriteLine();
    }

    static void PrintColoredArray(int[] array, int minIndex, int maxIndex)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (i == minIndex)
            {
                Console.ForegroundColor = ConsoleColor.Blue; // Синий цвет для минимального элемента
                Console.Write($"{array[i],4} ");
                Console.ResetColor();
            }
            else if (i == maxIndex)
            {
                Console.ForegroundColor = ConsoleColor.Red; // Красный цвет для максимального элемента
                Console.Write($"{array[i],4} ");
                Console.ResetColor();
            }
            else
            {
                Console.Write($"{array[i],4} ");
            }
        }
        Console.WriteLine();
    }
}