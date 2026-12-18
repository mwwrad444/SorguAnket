using System.Text.Json;

namespace SorguAnket
{
    // Anketin bir sualı
    public class Question
    {
        public string Text { get; set; } = "";
        public List<string> Options { get; set; } = new List<string>();   // cavab variantları
        public List<int> Votes { get; set; } = new List<int>();           // hər variantı neçə nəfər seçib
    }

    // Anket
    public class Survey
    {
        public string Title { get; set; } = "";
        public List<Question> Questions { get; set; } = new List<Question>();
        public List<string> Respondents { get; set; } = new List<string>();   // anketi dolduranlar
    }

    // Bütün anketlər burada saxlanılır və fayla yazılır
    public static class Data
    {
        public static List<Survey> Surveys = new List<Survey>();

        private static string fileName = "anketler.json";

        // Proqram açılanda anketləri fayldan oxuyur
        public static void Load()
        {
            if (File.Exists(fileName))
            {
                string json = File.ReadAllText(fileName);
                Surveys = JsonSerializer.Deserialize<List<Survey>>(json);
            }
            else
            {
                AddSampleSurvey();
            }
        }

        // Anketləri fayla yazır
        public static void Save()
        {
            string json = JsonSerializer.Serialize(Surveys);
            File.WriteAllText(fileName, json);
        }

        // Fayl yoxdursa bir nümunə anket yaradılır
        private static void AddSampleSurvey()
        {
            Survey survey = new Survey();
            survey.Title = "Tələbələrin sosial şəbəkə istifadəsi";

            Question q1 = new Question();
            q1.Text = "Gündə sosial şəbəkələrdə nə qədər vaxt keçirirsiniz?";
            q1.Options = new List<string> { "1 saatdan az", "1-3 saat", "3 saatdan çox" };
            q1.Votes = new List<int> { 0, 0, 0 };

            Question q2 = new Question();
            q2.Text = "Ən çox hansı sosial şəbəkədən istifadə edirsiniz?";
            q2.Options = new List<string> { "Instagram", "TikTok", "YouTube", "Telegram" };
            q2.Votes = new List<int> { 0, 0, 0, 0 };

            survey.Questions.Add(q1);
            survey.Questions.Add(q2);
            Surveys.Add(survey);
        }
    }
}
