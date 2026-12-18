namespace SorguAnket
{
    partial class NewSurveyForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblQuestion = new Label();
            txtQuestion = new TextBox();
            lblOptions = new Label();
            txtOptions = new TextBox();
            btnAddQuestion = new Button();
            lblQuestions = new Label();
            lstQuestions = new ListBox();
            btnSave = new Button();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(70, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Anketin adı:";
            //
            // txtTitle
            //
            txtTitle.Location = new Point(12, 35);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(560, 23);
            txtTitle.TabIndex = 1;
            //
            // lblQuestion
            //
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(12, 75);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(33, 15);
            lblQuestion.TabIndex = 2;
            lblQuestion.Text = "Sual:";
            //
            // txtQuestion
            //
            txtQuestion.Location = new Point(12, 95);
            txtQuestion.Name = "txtQuestion";
            txtQuestion.Size = new Size(270, 23);
            txtQuestion.TabIndex = 3;
            //
            // lblOptions
            //
            lblOptions.AutoSize = true;
            lblOptions.Location = new Point(12, 130);
            lblOptions.Name = "lblOptions";
            lblOptions.Size = new Size(200, 15);
            lblOptions.TabIndex = 4;
            lblOptions.Text = "Variantlar (hər sətirdə bir variant):";
            //
            // txtOptions
            //
            txtOptions.Location = new Point(12, 150);
            txtOptions.Multiline = true;
            txtOptions.Name = "txtOptions";
            txtOptions.Size = new Size(270, 120);
            txtOptions.TabIndex = 5;
            //
            // btnAddQuestion
            //
            btnAddQuestion.Location = new Point(12, 280);
            btnAddQuestion.Name = "btnAddQuestion";
            btnAddQuestion.Size = new Size(270, 36);
            btnAddQuestion.TabIndex = 6;
            btnAddQuestion.Text = "Sualı əlavə et";
            btnAddQuestion.UseVisualStyleBackColor = true;
            btnAddQuestion.Click += btnAddQuestion_Click;
            //
            // lblQuestions
            //
            lblQuestions.AutoSize = true;
            lblQuestions.Location = new Point(300, 75);
            lblQuestions.Name = "lblQuestions";
            lblQuestions.Size = new Size(120, 15);
            lblQuestions.TabIndex = 7;
            lblQuestions.Text = "Əlavə edilmiş suallar:";
            //
            // lstQuestions
            //
            lstQuestions.FormattingEnabled = true;
            lstQuestions.ItemHeight = 15;
            lstQuestions.Location = new Point(300, 95);
            lstQuestions.Name = "lstQuestions";
            lstQuestions.Size = new Size(272, 169);
            lstQuestions.TabIndex = 8;
            //
            // btnSave
            //
            btnSave.Location = new Point(300, 280);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(272, 36);
            btnSave.TabIndex = 9;
            btnSave.Text = "Anketi yadda saxla";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // NewSurveyForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 331);
            Controls.Add(btnSave);
            Controls.Add(lstQuestions);
            Controls.Add(lblQuestions);
            Controls.Add(btnAddQuestion);
            Controls.Add(txtOptions);
            Controls.Add(lblOptions);
            Controls.Add(txtQuestion);
            Controls.Add(lblQuestion);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Name = "NewSurveyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni anket";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblQuestion;
        private TextBox txtQuestion;
        private Label lblOptions;
        private TextBox txtOptions;
        private Button btnAddQuestion;
        private Label lblQuestions;
        private ListBox lstQuestions;
        private Button btnSave;
    }
}
