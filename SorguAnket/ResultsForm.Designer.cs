namespace SorguAnket
{
    partial class ResultsForm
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
            lstResults = new ListBox();
            SuspendLayout();
            //
            // lstResults
            //
            lstResults.Dock = DockStyle.Fill;
            lstResults.FormattingEnabled = true;
            lstResults.ItemHeight = 15;
            lstResults.Location = new Point(0, 0);
            lstResults.Name = "lstResults";
            lstResults.Size = new Size(484, 411);
            lstResults.TabIndex = 0;
            //
            // ResultsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 411);
            Controls.Add(lstResults);
            Name = "ResultsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nəticələr";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstResults;
    }
}
