using System;

namespace GuessPolitician
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ИГРА 'УГАДАЙ ПОЛИТИКА' ===");
            Console.WriteLine("Известные политики");

            KnowledgeBase knowledgeBase = new KnowledgeBase();

            while (true)
            {
                PrintMenu();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        knowledgeBase.GuessMode();
                        break;
                    case "2":
                        knowledgeBase.CheckMode();
                        break;
                    case "3":
                        Console.WriteLine("\n=== РЕЖИМ ОБУЧЕНИЯ ===");
                        knowledgeBase.GuessMode(); 
                        break;
                    case "4":
                        knowledgeBase.AnalysisMode();
                        break;
                    case "5":
                        knowledgeBase.SaveKnowledgeBase();
                        break;
                    case "6":
                        knowledgeBase.ShowFullBase();
                        break;
                    case "0":
                        knowledgeBase.SaveKnowledgeBase();
                        Console.WriteLine("Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1. Режим поиска ответа");
            Console.WriteLine("2. Режим проверки");
            Console.WriteLine("3. Режим обучения");
            Console.WriteLine("4. Режим анализа базы знаний");
            Console.WriteLine("5. Сохранить базу знаний");
            Console.WriteLine("6. Показать всю базу знаний");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите режим: ");
        }
    }
}