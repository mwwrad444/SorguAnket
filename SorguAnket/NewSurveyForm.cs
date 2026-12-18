namespace SorguAnket
{
    // Yeni anketin yaradılması
    public partial class NewSurveyForm : Form
    {
        // Yaradılan anket
        private Survey survey = new Survey();

        public NewSurveyForm()
        {
            InitializeComponent();
        }

        // Yazılmış sualı anketə əlavə edir
        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            if (txtQuestion.Text == "")
            {
                MessageBox.Show("Sualı yazın.");
                return;
            }

            Question question = new Question();
            question.Text = txtQuestion.Text;

            // Hər sətir bir variantdır
            foreach (string line in txtOptions.Lines)
            {
                if (line.Trim() != "")
                {
                    question.Options.Add(line.Trim());
                    question.Votes.Add(0);   // hələ heç kim seçməyib
                }
            }

            if (question.Options.Count < 2)
            {
                MessageBox.Show("Ən azı 2 variant yazın (hər sətirdə bir variant).");
                return;
            }

            survey.Questions.Add(question);
            lstQuestions.Items.Add(question.Text);

            txtQuestion.Clear();
            txtOptions.Clear();
        }

        // Anketi yadda saxlayır
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Anketin adını yazın.");
                return;
            }
            if (survey.Questions.Count == 0)
            {
                MessageBox.Show("Ən azı bir sual əlavə edin.");
                return;
            }

            survey.Title = txtTitle.Text;
            Data.Surveys.Add(survey);
            Data.Save();
            Close();
        }
    }
}
