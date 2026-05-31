using System;

namespace Lab3_Version1
{
    public class Conference
    {
        // === РОЛЬ СУТНОСТІ (З таблиці) ===
        public string Role { get; } = "Захід для представлення наукових доповідей";
        // Мають бути приватні поля
        // === АТРИБУТИ СУТНОСТІ ===
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public string[] Topics { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; }

        public Conference(string name, DateTime date, string location, string[] topics, DateTime deadline, bool isActive)
        {
            Name = name;
            Date = date;
            Location = location;
            Topics = topics;
            Deadline = deadline;
            IsActive = isActive;
        }

        // === ОПЕРАЦІЇ ТА УМОВИ ВИКОНАННЯ ===

        // Операція: Перевірити відповідність теми
        public bool CheckTopicMatch(string authorTopic)
        {
            string lowerTopic = authorTopic.ToLower();
            foreach (var topic in Topics)
            {
                if (lowerTopic.Contains(topic.ToLower())) return true;
            }
            return false;
        }

        // Операція: Реєструвати учасників
        public bool RegisterParticipant(Author author, Service service)
        {
            // Умова: Прийом відкрито
            if (!IsActive)
            {
                service.PrintMessage("Умова не виконана: Прийом закрито (Конференція в архіві).");
                return false;
            }
            service.PrintMessage($"Учасника {author.LastName} успішно зареєстровано.");
            return true;
        }

        // Операція: Отримати доповідь
        public bool ReceivePaper(Author author, Service service) // Тут робити перевірку на дедлайн, спочатку перевірка на дедлайн
        {
            // Умова: Тема доповіді відповідає напрямку
            if (!CheckTopicMatch(author.PaperTopic))
            {
                service.PrintMessage("Умова не виконана: Тема доповіді НЕ відповідає напрямкам конференції.");
                return false;
            }
            // Умова: Дедлайн не перевищено
            service.PrintMessage("Доповідь отримана. Тема відповідає напрямку.");
            return true;
        }

        // Операція: Рецензувати доповідь
        public bool ReviewPaper(Author author, Service service)
        {
            service.PrintMessage("Проводиться рецензування доповіді...");
            // Імітація рецензування (80% шанс на позитивну рецензію)
            bool isPositive = new Random().Next(1, 100) > 20;
            return isPositive;
        }

        // Операція: Прийняти доповідь
        public void AcceptPaper(Author author, bool isReviewPositive, Service service)
        {
            // Умова: Доповідь прийнята, якщо рецензія позитивна
            if (isReviewPositive)
            {
                service.PrintMessage($"Доповідь автора {author.LastName} ПРИЙНЯТА для виступу.");
            }
            else
            {
                RejectPaper(author, service);
            }
        }

        // Операція: Відхилити доповідь
        public void RejectPaper(Author author, Service service)
        {
            // Умова: Доповідь відхилена, якщо рецензія негативна
            service.PrintMessage($"Доповідь автора {author.LastName} ВІДХИЛЕНА через негативну рецензію.");
        }

        // Операція: Друкувати доповідь
        public void PrintPaper(Author author, bool isAccepted, Service service)
        {
            // Умова: Доповідь має бути прийнята
            if (isAccepted)
            {
                service.PrintMessage($"Доповідь '{author.PaperTopic}' відправлено до друку у збірник конференції.");
            }
        }
    }
}