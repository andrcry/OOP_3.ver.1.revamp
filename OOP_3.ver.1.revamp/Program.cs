using System;

namespace Lab3_Version1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Service service = new Service();

            service.PrintMessage("=== СИСТЕМА УПРАВЛІННЯ КОНФЕРЕНЦІЄЮ (ВЕРСІЯ 1) ===");

            // 1. Створення конференції
            string[] topics = { "штучний інтелект", "програмування", "кібербезпека", "c#" };
            Conference conference = new Conference(
                "ІТ Інновації 2026",
                new DateTime(2026, 5, 20),
                "Київ",
                topics,
                new DateTime(2026, 4, 15),
                true);

            // 2. Реєстрація Автора
            service.PrintMessage("\n--- Введення даних автора ---");
            Author author = new Author();
            author.FirstName = service.ReadString("Введіть ім'я");
            author.LastName = service.ReadString("Введіть прізвище");
            author.Degree = service.ReadString("Науковий ступінь (Бакалавр/Магістр)");
            author.Status = service.ReadString("Статус (Студент/Аспірант/Викладач)");
            author.PaperTopic = service.ReadString("Тема доповіді");
            author.PaperPages = service.ReadInt("Кількість сторінок"); // Використовуємо ReadInt
            author.SubmissionDate = DateTime.Now; // Дата подачі

            service.PrintMessage("\n--- Обробка заявки ---");

            // 3. Сценарій взаємодії за таблицею:

            // Операція: Реєструвати учасників (Умова: Прийом відкрито)
            if (conference.RegisterParticipant(author, service)) 
            {
                // Операція: Подати доповідь (Умова: Досягнутий дедлайн)
                if (author.SubmitPaper(conference, service)) 
                {
                    // Операція: Отримати доповідь (Умова: Тема відповідає)
                    if (conference.ReceivePaper(author, service))
                    {
                        // Операція: Внести правки
                        author.MakeCorrections(service);

                        // Операція: Рецензувати доповідь
                        bool reviewResult = conference.ReviewPaper(author, service);

                        // Операція: Отримати рецензію
                        author.ReceiveReview(reviewResult, service);

                        // Операція: Прийняти / Відхилити
                        conference.AcceptPaper(author, reviewResult, service);

                        // Операція: Друкувати доповідь
                        conference.PrintPaper(author, reviewResult, service);

                        if (reviewResult)
                        {
                            double fee = author.CalculateFee();
                            service.PrintMessage($"\n[Квитанція] До сплати за участь: {fee} грн.");
                            service.WriteToFile($"Учасник {author.LastName} допущений. Сплачено: {fee} грн.");
                        }
                    }
                }
            }

            service.PrintMessage("\nРоботу програми завершено.");
        }
    }
}