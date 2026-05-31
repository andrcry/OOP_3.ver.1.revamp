using System;

namespace Lab3_Version1
{
    public partial class Author
    {
        // === РОЛЬ СУТНОСТІ ===
        public string Role { get; } = "Учасник конференції, який готує і подає наукову доповідь";

        // === АТРИБУТИ СУТНОСТІ ===
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Degree { get; set; }
        public string PaperTopic { get; set; }
        public int PaperPages { get; set; }
        public DateTime SubmissionDate { get; set; } 
        public string Status { get; set; }

        public Author()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Degree = string.Empty;
            PaperTopic = string.Empty;
            PaperPages = 0;
            Status = string.Empty;
        }

        public Author(string firstName, string lastName, string degree, string paperTopic, int paperPages, DateTime submissionDate, string status)
        {
            FirstName = firstName;
            LastName = lastName;
            Degree = degree;
            PaperTopic = paperTopic;
            PaperPages = paperPages;
            SubmissionDate = submissionDate;
            Status = status;
        }

        // === ОПЕРАЦІЇ ТА УМОВИ ВИКОНАННЯ ===

        // Операція: Подати доповідь
        public bool SubmitPaper(Conference conference, Service service) //Не можна передевати конференцію параметром, в конференції метод прийняти доповідь, там перевірка на дедлайн
        {
            // Умови: Досягнутий дедлайн, Тема відповідає (перевіряється через конференцію)
            if (SubmissionDate > conference.Deadline)
            {
                service.PrintMessage("Умова не виконана: Пропущено дедлайн подачі!");
                return false;
            }
            service.PrintMessage($"Автор {LastName} подав доповідь вчасно.");
            return true;
        }

        // Операція: Внести правки до тексту доповіді
        public void MakeCorrections(Service service)
        {
            // Умова: Форматування відповідає вимогам (імітація виправлення)
            service.PrintMessage($"{LastName} вносить правки. Тепер форматування відповідає вимогам.");
        }

        // Операція: Отримати рецензію
        public void ReceiveReview(bool isPositive, Service service)
        {
            string res = isPositive ? "Позитивна" : "Негативна";
            service.PrintMessage($"Автор {LastName} ознайомився з рецензією: {res}");
        }

        // Операція: Розрахувати вартість участі
        public double CalculateFee()
        {
            double baseFee = 800;
            if (Status.ToLower() == "студент") return baseFee * 0.5;
            if (Status.ToLower() == "аспірант") return baseFee * 0.8;
            if (Status.ToLower() == "викладач") return 0;
            return baseFee;
        }
    }
}