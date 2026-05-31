using System;
using System.IO;

namespace Lab3_Version1
{
    public class Service
    {
        // === РОЛЬ СУТНОСТІ ===
        public string Role { get; } = "Технічний посередник: забезпечує обмін даними, введення/виведення, зберігає дані";

        // === АТРИБУТИ СУТНОСТІ ===
        public string OutputFormat { get; set; } = "TXT";
        public string FilePath { get; set; } = "Data.txt";
        public string DataToProcess { get; set; } = string.Empty;

        // === ОПЕРАЦІЇ ТА УМОВИ ВИКОНАННЯ ===

        // Операція: Вивести дані на консоль
        public void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        // Операція: Читати дані з консолі
        public string ReadString(string prompt)
        {
            Console.Write(prompt + ": ");
            return Console.ReadLine() ?? string.Empty; // ?? string.Empty виправляє попередження CS8603
        }

        // Операція: Читати числові дані з консолі (це знадобиться для PaperPages)
        public int ReadInt(string prompt)
        {
            Console.Write(prompt + ": ");
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                return result;
            }
            return 0; // Якщо ввели текст замість числа, повертаємо 0
        }

        // Операція: Записати дані у файл
        public void WriteToFile(string data)
        {
            // Умова: У файл потрібно записати значення атрибутів (згідно таблиці)
            DataToProcess = data;
            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine($"[{DateTime.Now}] {DataToProcess}");
            }
        }

        // Операція: Читати дані з файлу
        public void ReadFromFile()
        {
            if (File.Exists(FilePath))
            {
                string content = File.ReadAllText(FilePath);
                PrintMessage("\n--- Прочитано з файлу ---");
                PrintMessage(content);
            }
        }
    }
}