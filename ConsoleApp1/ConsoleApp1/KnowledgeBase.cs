using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace GuessPolitician
{
    public class KnowledgeBase
    {
        private TreeNode root;
        private readonly string filename = "knowledge_base.json";

        public KnowledgeBase()
        {
            LoadKnowledgeBase();
            if (root == null)
            {
                InitializeDefaultBase();
            }
        }

        private void InitializeDefaultBase()
        {
            root = new TreeNode("Является президентом России?")
            {
                YesNode = new TreeNode("Владимир Путин", true),
                NoNode = new TreeNode("Дональд Трамп", true)
            };
            Console.WriteLine("Создана начальная база знаний с 2 политиками.");
        }

        public void SaveKnowledgeBase()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(root, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(filename, json);
                Console.WriteLine($"База знаний сохранена в файл: {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void LoadKnowledgeBase()
        {
            if (!File.Exists(filename)) return;

            try
            {
                string json = File.ReadAllText(filename);
                root = JsonSerializer.Deserialize<TreeNode>(json);
                Console.WriteLine($"База знаний загружена из файла: {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
            }
        }

        public void GuessMode()
        {
            Console.WriteLine("\n=== РЕЖИМ ПОИСКА ОТВЕТА ===");
            Console.WriteLine("Загадайте политика...");
            TreeNode current = root;

            while (current != null)
            {
                if (current.IsPolitician)
                {
                    Console.Write($"Это {current.Politician}? (да/нет): ");
                    string answer = Console.ReadLine()?.Trim().ToLower();

                    if (answer == "да")
                    {
                        Console.WriteLine("Ура! Я угадал!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Сдаюсь. Помогите мне обучиться.");
                        LearnNewPolitician(current);
                        return;
                    }
                }
                else
                {
                    Console.Write($"{current.Question} (да/нет): ");
                    string answer = Console.ReadLine()?.Trim().ToLower();

                    if (answer == "да")
                    {
                        current = current.YesNode;
                    }
                    else
                    {
                        current = current.NoNode;
                    }
                }
            }
            Console.WriteLine("Не могу угадать. База знаний пуста.");
        }

        private void LearnNewPolitician(TreeNode wrongNode)
        {
            Console.Write("Кого вы загадали? ");
            string newPolitician = Console.ReadLine();

            Console.Write($"Задайте вопрос, который отличает '{newPolitician}' от '{wrongNode.Politician}': ");
            string newQuestion = Console.ReadLine();

            Console.Write($"Ответ на этот вопрос для '{newPolitician}'? (да/нет): ");
            string answer = Console.ReadLine()?.Trim().ToLower();

            TreeNode newQuestionNode = new TreeNode(newQuestion);
            TreeNode newPoliticianNode = new TreeNode(newPolitician, true);
            TreeNode oldPoliticianNode = new TreeNode(wrongNode.Politician, true);

            if (answer == "да")
            {
                newQuestionNode.YesNode = newPoliticianNode;
                newQuestionNode.NoNode = oldPoliticianNode;
            }
            else
            {
                newQuestionNode.YesNode = oldPoliticianNode;
                newQuestionNode.NoNode = newPoliticianNode;
            }

            ReplaceNode(wrongNode, newQuestionNode);
            Console.WriteLine("Спасибо! Я запомнил.");
        }

        private void ReplaceNode(TreeNode oldNode, TreeNode newNode)
        {
            if (root == oldNode)
            {
                root = newNode;
                return;
            }
            ReplaceNodeRecursive(root, oldNode, newNode);
        }

        private bool ReplaceNodeRecursive(TreeNode current, TreeNode oldNode, TreeNode newNode)
        {
            if (current == null) return false;

            if (current.YesNode == oldNode)
            {
                current.YesNode = newNode;
                return true;
            }
            if (current.NoNode == oldNode)
            {
                current.NoNode = newNode;
                return true;
            }
            return ReplaceNodeRecursive(current.YesNode, oldNode, newNode) ||
                   ReplaceNodeRecursive(current.NoNode, oldNode, newNode);
        }

        public void ShowFullBase()
        {
            Console.WriteLine("\n=== ВСЯ БАЗА ЗНАНИЙ ===");
            PrintTree(root, "");
        }

        private void PrintTree(TreeNode node, string indent)
        {
            if (node == null) return;

            if (node.IsPolitician)
            {
                Console.WriteLine(indent + "-> " + node.Politician);
            }
            else
            {
                Console.WriteLine(indent + "? " + node.Question);
                PrintTree(node.YesNode, indent + "  Да -> ");
                PrintTree(node.NoNode, indent + "  Нет -> ");
            }
        }

        public void CheckMode()
        {
            Console.WriteLine("\n=== РЕЖИМ ПРОВЕРКИ ===");
            GuessMode();
        }

        public void AnalysisMode()
        {
            Console.WriteLine("\n=== РЕЖИМ АНАЛИЗА ===");
            Console.WriteLine("1. Показать всю базу знаний");
            Console.WriteLine("2. Поиск политика в базе");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ShowFullBase();
                    break;
                case "2":
                    Console.Write("Введите имя политика: ");
                    string name = Console.ReadLine();
                    SearchPolitician(name, root, "");
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }

        private void SearchPolitician(string name, TreeNode node, string path)
        {
            if (node == null) return;

            if (node.IsPolitician)
            {
                if (node.Politician.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Найден: {path} -> {node.Politician}");
                }
            }
            else
            {
                SearchPolitician(name, node.YesNode, path + " Да -> " + node.Question);
                SearchPolitician(name, node.NoNode, path + " Нет -> " + node.Question);
            }
        }
    }
}