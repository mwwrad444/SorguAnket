namespace SorguAnket
{
    // Anketin doldurulması
    public partial class TakeSurveyForm : Form
    {
        private Survey survey;

        // Hər sual üçün yaradılmış GroupBox (içində RadioButton-lar var)
        private List<GroupBox> groups = new List<GroupBox>();

        public TakeSurveyForm(Survey survey)
        {
            InitializeComponent();
            this.survey = survey;
            Text = survey.Title;
            cmbGender.SelectedIndex = 0;
            CreateQuestions();
        }

        // Hər sual üçün GroupBox, hər variant üçün RadioButton yaradır
        private void CreateQuestions()
        {
            foreach (Question question in survey.Questions)
            {
                GroupBox group = new GroupBox();
                group.Text = question.Text;
                group.Width = 520;
                group.Height = 35 + question.Options.Count * 28;

                for (int i = 0; i < question.Options.Count; i++)
                {
                    RadioButton radio = new RadioButton();
                    radio.Text = question.Options[i];
                    radio.AutoSize = true;
                    radio.Location = new Point(15, 25 + i * 28);
                    group.Controls.Add(radio);
                }

                groups.Add(group);
                pnlQuestions.Controls.Add(group);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Adınızı yazın.");
                return;
            }

            // Hər sualda seçilmiş variantın nömrəsini tapırıq
            List<int> selected = new List<int>();
            foreach (GroupBox group in groups)
            {
                int index = -1;
                for (int i = 0; i < group.Controls.Count; i++)
                {
                    RadioButton radio = (RadioButton)group.Controls[i];
                    if (radio.Checked)
                    {
                        index = i;
                    }
                }

                if (index == -1)
                {
                    MessageBox.Show("Bütün suallara cavab verin.");
                    return;
                }
                selected.Add(index);
            }

            // Seçilmiş variantların səsini 1 vahid artırırıq
            for (int i = 0; i < survey.Questions.Count; i++)
            {
                survey.Questions[i].Votes[selected[i]]++;
            }

            survey.Respondents.Add(txtName.Text + ", " + numAge.Value + " yaş, " + cmbGender.Text);
            Data.Save();

            MessageBox.Show("Cavablarınız qeydə alındı. Təşəkkür edirik!");
            Close();
        }
    }
}
