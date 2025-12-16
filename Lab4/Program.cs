using System;
using System.Collections.Generic;
using System.Text;

namespace Lab4
{
    class Program
    {
        static List<GameCharacter> characters = new();
        static int maxCount;

        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введіть N (макс. кількість об'єктів): ");
            while (!int.TryParse(Console.ReadLine(), out maxCount) || maxCount <= 0)
                Console.Write("Помилка. Введіть коректне N: ");

            while (true)
            {
                Console.WriteLine("\n1 – Додати об'єкт");
                Console.WriteLine("2 – Переглянути всі об'єкти");
                Console.WriteLine("3 – Знайти об'єкт");
                Console.WriteLine("4 – Продемонструвати поведінку");
                Console.WriteLine("5 – Видалити об'єкт");
                Console.WriteLine("6 – Продемонструвати static-методи");
                Console.WriteLine("0 – Вийти");

                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddCharacter(); break;
                    case "2": ShowAll(); break;
                    case "3": FindCharacter(); break;
                    case "4": characters[0].Attack(); break;
                    case "5": DeleteCharacter(); break;
                    case "6": DemoStatic(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний пункт."); break;
                }
            }
        }

        static void AddCharacter()
        {
            if (characters.Count >= maxCount)
            {
                Console.WriteLine("Досягнуто ліміту.");
                return;
            }

            Console.WriteLine("Введіть рядок (Name;Class;Level;Health):");
            string input = Console.ReadLine();

            if (GameCharacter.TryParse(input, out GameCharacter ch))
            {
                characters.Add(ch);
                Console.WriteLine("Обʼєкт додано.");
            }
        }

        static void ShowAll()
        {
            Console.WriteLine($"Кількість створених обʼєктів: {GameCharacter.Counter}");
            foreach (var c in characters)
                Console.WriteLine(c.ToString());
        }

        static void FindCharacter()
        {
            Console.Write("Імʼя: ");
            string name = Console.ReadLine();
            foreach (var c in characters)
                if (c.Name == name)
                    Console.WriteLine(c);
        }

        static void DeleteCharacter()
        {
            Console.Write("Імʼя для видалення: ");
            string name = Console.ReadLine();
            characters.RemoveAll(c => c.Name == name);
        }

        static void DemoStatic()
        {
            Console.WriteLine($"DefaultMaxHealth = {GameCharacter.DefaultMaxHealth}");
            Console.WriteLine("Персонаж рівня 12 сильний? " +
                GameCharacter.IsStrongCharacter(12));
        }
    }

}
