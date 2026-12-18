namespace SorguAnket
{
    partial class TakeSurveyForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblAge = new Label();
            numAge = new NumericUpDown();
            lblGender = new Label();
            cmbGender = new ComboBox();
            pnlQuestions = new FlowLayoutPanel();
            btnSubmit = new Button();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 18);
            lblName.Name = "lblName";
            lblName.Size = new Size(25, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Ad:";
            //
            // txtName
            //
            txtName.Location = new Point(45, 15);
            txtName.Name = "txtName";
            txtName.Size = new Size(190, 23);
            txtName.TabIndex = 1;
            //
            // lblAge
            //
            lblAge.AutoSize = true;
            lblAge.Location = new Point(250, 18);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(27, 15);
            lblAge.TabIndex = 2;
            lblAge.Text = "Yaş:";
            //
            // numAge
            //
            numAge.Location = new Point(285, 15);
            numAge.Minimum = new decimal(new int[] { 7, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(60, 23);
            numAge.TabIndex = 3;
            numAge.Value = new decimal(new int[] { 18, 0, 0, 0 });
            //
            // lblGender
            //
            lblGender.AutoSize = true;
            lblGender.Location = new Point(365, 18);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(33, 15);
            lblGender.TabIndex = 4;
            lblGender.Text = "Cins:";
            //
            // cmbGender
            //
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Kişi", "Qadın" });
            cmbGender.Location = new Point(405, 15);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(155, 23);
            cmbGender.TabIndex = 5;
            //
            // pnlQuestions
            //
            pnlQuestions.AutoScroll = true;
            pnlQuestions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuestions.FlowDirection = FlowDirection.TopDown;
            pnlQuestions.Location = new Point(12, 50);
            pnlQuestions.Name = "pnlQuestions";
            pnlQuestions.Size = new Size(548, 340);
            pnlQuestions.TabIndex = 6;
            pnlQuestions.WrapContents = false;
            //
            // btnSubmit
            //
            btnSubmit.Location = new Point(12, 400);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(548, 38);
            btnSubmit.TabIndex = 7;
            btnSubmit.Text = "Cavabları göndər";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            //
            // TakeSurveyForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 450);
            Controls.Add(btnSubmit);
            Controls.Add(pnlQuestions);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(numAge);
            Controls.Add(lblAge);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "TakeSurveyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Anket";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblAge;
        private NumericUpDown numAge;
        private Label lblGender;
        private ComboBox cmbGender;
        private FlowLayoutPanel pnlQuestions;
        private Button btnSubmit;
    }
}
