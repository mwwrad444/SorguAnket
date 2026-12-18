namespace SorguAnket
{
    // Əsas pəncərə: anketlərin siyahısı
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Data.Load();
            ShowSurveys();
        }

        // Anketlərin adlarını siyahıya yazır
        private void ShowSurveys()
        {
            lstSurveys.Items.Clear();
            foreach (Survey survey in Data.Surveys)
            {
                lstSurveys.Items.Add(survey.Title);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewSurveyForm form = new NewSurveyForm();
            form.ShowDialog();
            ShowSurveys();
        }

        private void btnTake_Click(object sender, EventArgs e)
        {
            if (lstSurveys.SelectedIndex == -1)
            {
                MessageBox.Show("Əvvəlcə anket seçin.");
                return;
            }

            Survey survey = Data.Surveys[lstSurveys.SelectedIndex];
            TakeSurveyForm form = new TakeSurveyForm(survey);
            form.ShowDialog();
        }

        private void btnResults_Click(object sender, EventArgs e)
        {
            if (lstSurveys.SelectedIndex == -1)
            {
                MessageBox.Show("Əvvəlcə anket seçin.");
                return;
            }

            Survey survey = Data.Surveys[lstSurveys.SelectedIndex];
            ResultsForm form = new ResultsForm(survey);
            form.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstSurveys.SelectedIndex == -1)
            {
                MessageBox.Show("Əvvəlcə anket seçin.");
                return;
            }

            DialogResult answer = MessageBox.Show("Anket silinsin?", "Silmə", MessageBoxButtons.YesNo);
            if (answer == DialogResult.Yes)
            {
                Data.Surveys.RemoveAt(lstSurveys.SelectedIndex);
                Data.Save();
                ShowSurveys();
            }
        }
    }
}
