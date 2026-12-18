namespace SorguAnket
{
    partial class MainForm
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
            lblHeader = new Label();
            lstSurveys = new ListBox();
            btnNew = new Button();
            btnTake = new Button();
            btnResults = new Button();
            btnDelete = new Button();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(280, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Sosial anket və sorğu proqramı";
            //
            // lstSurveys
            //
            lstSurveys.FormattingEnabled = true;
            lstSurveys.ItemHeight = 15;
            lstSurveys.Location = new Point(12, 50);
            lstSurveys.Name = "lstSurveys";
            lstSurveys.Size = new Size(360, 229);
            lstSurveys.TabIndex = 1;
            //
            // btnNew
            //
            btnNew.Location = new Point(385, 50);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(150, 40);
            btnNew.TabIndex = 2;
            btnNew.Text = "Yeni anket";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            //
            // btnTake
            //
            btnTake.Location = new Point(385, 96);
            btnTake.Name = "btnTake";
            btnTake.Size = new Size(150, 40);
            btnTake.TabIndex = 3;
            btnTake.Text = "Anketi doldur";
            btnTake.UseVisualStyleBackColor = true;
            btnTake.Click += btnTake_Click;
            //
            // btnResults
            //
            btnResults.Location = new Point(385, 142);
            btnResults.Name = "btnResults";
            btnResults.Size = new Size(150, 40);
            btnResults.TabIndex = 4;
            btnResults.Text = "Nəticələr";
            btnResults.UseVisualStyleBackColor = true;
            btnResults.Click += btnResults_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(385, 188);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 40);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Anketi sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 296);
            Controls.Add(btnDelete);
            Controls.Add(btnResults);
            Controls.Add(btnTake);
            Controls.Add(btnNew);
            Controls.Add(lstSurveys);
            Controls.Add(lblHeader);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sorğu anket";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeader;
        private ListBox lstSurveys;
        private Button btnNew;
        private Button btnTake;
        private Button btnResults;
        private Button btnDelete;
    }
}
