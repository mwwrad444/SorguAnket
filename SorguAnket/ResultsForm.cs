namespace SorguAnket
{
    // Anketin nəticələri
    public partial class ResultsForm : Form
    {
        public ResultsForm(Survey survey)
        {
            InitializeComponent();
            Text = survey.Title + " - nəticələr";

            int total = survey.Respondents.Count;   // anketi dolduranların sayı
            lstResults.Items.Add("Cavab verənlərin sayı: " + total);
            lstResults.Items.Add("");

            // Hər sual üçün variantların neçə səs və neçə faiz topladığı
            foreach (Question question in survey.Questions)
            {
                lstResults.Items.Add(question.Text);
                for (int i = 0; i < question.Options.Count; i++)
                {
                    int votes = question.Votes[i];
                    int percent = 0;
                    if (total > 0)
                    {
                        percent = votes * 100 / total;
                    }
                    lstResults.Items.Add("     " + question.Options[i] + " - " + votes + " nəfər (" + percent + "%)");
                }
                lstResults.Items.Add("");
            }

            lstResults.Items.Add("Anketi dolduranlar:");
            foreach (string respondent in survey.Respondents)
            {
                lstResults.Items.Add("     " + respondent);
            }
        }
    }
}
