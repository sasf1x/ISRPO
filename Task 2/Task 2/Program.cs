using System;

class Program
{
    static void Main()
    {
        // Запрос размеров двух массивов у пользователя
        int size1 = GetArraySize("Введите размер первого массива (от 1 до 30): ");
        int size2 = GetArraySize("Введите размер второго массива (от 1 до 30): ");

        // Пустая строка для разделения ввода и вывода
        Console.WriteLine();

        // Генерация массивов с случайными числами
        int[] array1 = GenerateRandomArray(size1);
        int[] array2 = GenerateRandomArray(size2);

        // Вывод элементов массивов
        DisplayArray(array1, "Элементы первого массива: ");
        DisplayArray(array2, "Элементы второго массива: ");

        // Подсчет нечетных элементов в каждом массиве
        int oddCount1 = CountOddElements(array1);
        int oddCount2 = CountOddElements(array2);

        // Вывод количества нечетных элементов
        Console.WriteLine($"Количество нечетных элементов в первом массиве: {oddCount1}");
        Console.WriteLine($"Количество нечетных элементов во втором массиве: {oddCount2}");

        // Сравнение количества нечетных элементов и вывод соответствующих результатов
        if (oddCount1 > oddCount2)
            DisplayOddElementsInColor(array1, "Нечетные элементы первого массива:");
        else if (oddCount2 > oddCount1)
            DisplayOddElementsInColor(array2, "Нечетные элементы второго массива:");
        else
            Console.WriteLine("Количество нечетных элементов в обоих массивах одинаково.");
    }

    // Метод для получения размера массива от пользователя
    static int GetArraySize(string message)
    {
        int size;
        while (true)
        {
            Console.Write(message);
            // Проверка на корректный ввод размера массива
            if (int.TryParse(Console.ReadLine(), out size) && size >= 1 && size <= 30)
                return size; // Возвращаем корректный размер
            else

            Console.WriteLine("Ошибка ввода! Пожалуйста, введите целое число от 1 до 30.");
        }
    }

    // Метод для генерации массива случайных чисел от -100 до 100
    static int[] GenerateRandomArray(int size)
    {
        Random random = new Random();
        int[] array = new int[size];

        for (int i = 0; i < size; i++) { 
            array[i] = random.Next(-100, 101); // Заполнение массива случайными числами
        }
        return array;
    }

    // Метод для вывода элементов массива на экран с сообщением
    static void DisplayArray(int[] array, string message)
    {
        Console.WriteLine(message);
        Console.WriteLine(string.Join(" ", array)); // Вывод элементов через пробел
    }

    // Метод для подсчета нечетных элементов в массиве
    static int CountOddElements(int[] array)
    {
        int count = 0;

        foreach (var item in array)
            if (item % 2 != 0) count++; // Увеличиваем счетчик для нечетных чисел

        return count; // Возвращаем количество нечетных элементов
    }

    // Метод для вывода нечетных элементов массива с окрашиванием в зеленый цвет
    static void DisplayOddElementsInColor(int[] array, string message)
    {
        Console.WriteLine(message);

        foreach (var item in array)
        {
            if (item % 2 != 0) // Проверка на нечетность
            {
                Console.ForegroundColor = ConsoleColor.Green; // Установка цвета текста на зеленый
                Console.Write(item + " "); // Вывод нечетного элемента
                Console.ResetColor(); // Сброс цвета текста к стандартному
            }
            else
            {
                Console.Write(item + " "); // Вывод четного элемента без окраски
            }
        }

        Console.WriteLine(); // Переход на новую строку после вывода массива
    }
}