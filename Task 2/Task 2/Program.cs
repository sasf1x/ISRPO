using System;

class Program
{
    static void Main(string[] args)
    {
        int score = 0; // Счетчик правильных ответов
        int attempts = 0; // Счетчик попыток
        Random random = new Random(); // Генератор случайных чисел

        // Массив русских букв (включая заглавные и строчные)
        char[] russianLetters = "абвгдежзийклмнопрстуфхцчшщъыьэюя".ToCharArray();

        Console.WriteLine("Добро пожаловать в игру! Введите пустую строку для выхода.");

        while (true)
        {
            // Генерация случайной буквы
            char letter = russianLetters[random.Next(russianLetters.Length)]; // Случайная буква из массива
            // Генерация случайного числа от 0 до 4
            int expectedCount = random.Next(0, 5); // Случайное число от 0 до 4

            Console.WriteLine($"Случайно выбранная буква: '{letter}'");
            Console.WriteLine($"Ожидаемое количество вхождений: {expectedCount}");

            Console.Write("Введите слово: ");
            string word = Console.ReadLine();
            if (string.IsNullOrEmpty(word)) break; // Проверка на пустую строку

            attempts++; // Увеличиваем счетчик попыток

            // Подсчет вхождений буквы в слове
            int actualCount = CountOccurrences(word, letter);

            // Проверка правильности ответа
            if (actualCount == expectedCount)
            {
                Console.WriteLine("Правильно!");
                score++; // Увеличиваем счетчик правильных ответов
            }
            else
            {
                Console.WriteLine($"Неправильно. Ожидалось {expectedCount}, но найдено {actualCount}.");
            }

            Console.WriteLine(); // Пустая строка для разделения итераций
        }

        // Вывод результатов
        Console.WriteLine($"Вы набрали {score} баллов из {attempts} попыток.");
        if (attempts > 0)
        {
            Console.WriteLine($"Ваш итоговый балл: {((double)score / attempts) * 100:F2} из 100.");
        }
        else
        {
            Console.WriteLine("Вы не сделали ни одной попытки.");
        }

        Console.WriteLine("Спасибо за игру!");
    }

    // Метод для подсчета вхождений буквы в слово с учетом регистра
    static int CountOccurrences(string word, char letter)
    {
        int count = 0;

        // Приводим букву к нижнему регистру для сравнения
        char lowerLetter = char.ToLower(letter);

        foreach (char c in word)
        {
            if (char.ToLower(c) == lowerLetter) // Приводим символ слова к нижнему регистру для сравнения
            {
                count++;
            }
        }

        return count;
    }
}