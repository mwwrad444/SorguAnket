namespace SorguAnket
{
    partial class Form1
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
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            numericUpDown1 = new NumericUpDown();
            label3 = new Label();
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            groupBox2 = new GroupBox();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            radioButton7 = new RadioButton();
            groupBox3 = new GroupBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            groupBox4 = new GroupBox();
            radioButton8 = new RadioButton();
            radioButton9 = new RadioButton();
            radioButton10 = new RadioButton();
            button1 = new Button();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            textBox2 = new TextBox();
            button5 = new Button();
            button2 = new Button();
            button3 = new Button();
            listBox1 = new ListBox();
            label5 = new Label();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Ad, soyad:";
            //
            // textBox1
            //
            textBox1.Location = new Point(90, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(302, 23);
            textBox1.TabIndex = 1;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(27, 15);
            label2.TabIndex = 2;
            label2.Text = "Yaş:";
            //
            // numericUpDown1
            //
            numericUpDown1.Location = new Point(90, 45);
            numericUpDown1.Minimum = new decimal(new int[] { 7, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(70, 23);
            numericUpDown1.TabIndex = 3;
            numericUpDown1.Value = new decimal(new int[] { 18, 0, 0, 0 });
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new Point(180, 47);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 4;
            label3.Text = "Cins:";
            //
            // comboBox1
            //
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Kişi", "Qadın" });
            comboBox1.Location = new Point(225, 44);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(167, 23);
            comboBox1.TabIndex = 5;
            //
            // groupBox1
            //
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton3);
            groupBox1.Location = new Point(12, 80);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(380, 110);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "1. Gündə sosial şəbəkələrdə nə qədər vaxt keçirirsiniz?";
            //
            // radioButton1
            //
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(15, 25);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(95, 19);
            radioButton1.TabIndex = 0;
            radioButton1.Text = "1 saatdan az";
            radioButton1.UseVisualStyleBackColor = true;
            //
            // radioButton2
            //
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(15, 50);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(68, 19);
            radioButton2.TabIndex = 1;
            radioButton2.Text = "1-3 saat";
            radioButton2.UseVisualStyleBackColor = true;
            //
            // radioButton3
            //
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(15, 75);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(103, 19);
            radioButton3.TabIndex = 2;
            radioButton3.Text = "3 saatdan çox";
            radioButton3.UseVisualStyleBackColor = true;
            //
            // groupBox2
            //
            groupBox2.Controls.Add(radioButton4);
            groupBox2.Controls.Add(radioButton5);
            groupBox2.Controls.Add(radioButton6);
            groupBox2.Controls.Add(radioButton7);
            groupBox2.Location = new Point(12, 196);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(380, 135);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "2. Ən çox hansı sosial şəbəkədən istifadə edirsiniz?";
            //
            // radioButton4
            //
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(15, 25);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(78, 19);
            radioButton4.TabIndex = 0;
            radioButton4.Text = "Instagram";
            radioButton4.UseVisualStyleBackColor = true;
            //
            // radioButton5
            //
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(15, 50);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(59, 19);
            radioButton5.TabIndex = 1;
            radioButton5.Text = "TikTok";
            radioButton5.UseVisualStyleBackColor = true;
            //
            // radioButton6
            //
            radioButton6.AutoSize = true;
            radioButton6.Location = new Point(15, 75);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(71, 19);
            radioButton6.TabIndex = 2;
            radioButton6.Text = "YouTube";
            radioButton6.UseVisualStyleBackColor = true;
            //
            // radioButton7
            //
            radioButton7.AutoSize = true;
            radioButton7.Location = new Point(15, 100);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(75, 19);
            radioButton7.TabIndex = 3;
            radioButton7.Text = "Telegram";
            radioButton7.UseVisualStyleBackColor = true;
            //
            // groupBox3
            //
            groupBox3.Controls.Add(checkBox1);
            groupBox3.Controls.Add(checkBox2);
            groupBox3.Controls.Add(checkBox3);
            groupBox3.Controls.Add(checkBox4);
            groupBox3.Location = new Point(12, 337);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(380, 135);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "3. Nə üçün istifadə edirsiniz? (bir neçə cavab olar)";
            //
            // checkBox1
            //
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(15, 25);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(74, 19);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Ünsiyyət";
            checkBox1.UseVisualStyleBackColor = true;
            //
            // checkBox2
            //
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(15, 50);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(70, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Əyləncə";
            checkBox2.UseVisualStyleBackColor = true;
            //
            // checkBox3
            //
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(15, 75);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(58, 19);
            checkBox3.TabIndex = 2;
            checkBox3.Text = "Təhsil";
            checkBox3.UseVisualStyleBackColor = true;
            //
            // checkBox4
            //
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(15, 100);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(74, 19);
            checkBox4.TabIndex = 3;
            checkBox4.Text = "Xəbərlər";
            checkBox4.UseVisualStyleBackColor = true;
            //
            // groupBox4
            //
            groupBox4.Controls.Add(radioButton8);
            groupBox4.Controls.Add(radioButton9);
            groupBox4.Controls.Add(radioButton10);
            groupBox4.Location = new Point(12, 478);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(380, 110);
            groupBox4.TabIndex = 9;
            groupBox4.TabStop = false;
            groupBox4.Text = "4. Sosial şəbəkələr dərslərinizə mane olurmu?";
            //
            // radioButton8
            //
            radioButton8.AutoSize = true;
            radioButton8.Location = new Point(15, 25);
            radioButton8.Name = "radioButton8";
            radioButton8.Size = new Size(46, 19);
            radioButton8.TabIndex = 0;
            radioButton8.Text = "Bəli";
            radioButton8.UseVisualStyleBackColor = true;
            //
            // radioButton9
            //
            radioButton9.AutoSize = true;
            radioButton9.Location = new Point(15, 50);
            radioButton9.Name = "radioButton9";
            radioButton9.Size = new Size(60, 19);
            radioButton9.TabIndex = 1;
            radioButton9.Text = "Bəzən";
            radioButton9.UseVisualStyleBackColor = true;
            //
            // radioButton10
            //
            radioButton10.AutoSize = true;
            radioButton10.Location = new Point(15, 75);
            radioButton10.Name = "radioButton10";
            radioButton10.Size = new Size(49, 19);
            radioButton10.TabIndex = 2;
            radioButton10.Text = "Xeyr";
            radioButton10.UseVisualStyleBackColor = true;
            //
            // button1
            //
            button1.Location = new Point(12, 596);
            button1.Name = "button1";
            button1.Size = new Size(380, 34);
            button1.TabIndex = 10;
            button1.Text = "Cavabı əlavə et";
            button1.BackColor = Color.SeaGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Location = new Point(405, 15);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 11;
            label4.Text = "Cavablar:";
            //
            // dataGridView1
            //
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dataGridView1.Location = new Point(405, 35);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(683, 250);
            dataGridView1.TabIndex = 12;
            //
            // Column1
            //
            Column1.HeaderText = "Ad, soyad";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 120;
            //
            // Column2
            //
            Column2.HeaderText = "Yaş";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 45;
            //
            // Column3
            //
            Column3.HeaderText = "Cins";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 60;
            //
            // Column4
            //
            Column4.HeaderText = "Sual 1";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            //
            // Column5
            //
            Column5.HeaderText = "Sual 2";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 85;
            //
            // Column6
            //
            Column6.HeaderText = "Sual 3";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 190;
            //
            // Column7
            //
            Column7.HeaderText = "Sual 4";
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            Column7.Width = 65;
            //
            // textBox2
            //
            textBox2.Location = new Point(405, 295);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 23);
            textBox2.TabIndex = 13;
            //
            // button5
            //
            button5.Location = new Point(612, 293);
            button5.Name = "button5";
            button5.Size = new Size(130, 27);
            button5.TabIndex = 14;
            button5.Text = "Ada görə axtar";
            button5.BackColor = Color.LightSteelBlue;
            button5.FlatStyle = FlatStyle.Flat;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            //
            // button2
            //
            button2.Location = new Point(918, 293);
            button2.Name = "button2";
            button2.Size = new Size(170, 27);
            button2.TabIndex = 15;
            button2.Text = "Seçilmiş cavabı sil";
            button2.BackColor = Color.IndianRed;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            //
            // button3
            //
            button3.Location = new Point(405, 335);
            button3.Name = "button3";
            button3.Size = new Size(683, 34);
            button3.TabIndex = 16;
            button3.Text = "Nəticələri göstər";
            button3.BackColor = Color.SteelBlue;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            //
            // listBox1
            //
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(405, 378);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(683, 214);
            listBox1.TabIndex = 17;
            //
            // label5
            //
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(405, 606);
            label5.Name = "label5";
            label5.Size = new Size(130, 15);
            label5.TabIndex = 18;
            label5.Text = "Cavab verənlərin sayı: 0";
            //
            // button4
            //
            button4.Location = new Point(938, 596);
            button4.Name = "button4";
            button4.Size = new Size(150, 34);
            button4.TabIndex = 19;
            button4.Text = "Çıxış";
            button4.BackColor = Color.SlateGray;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.White;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1100, 642);
            Controls.Add(button4);
            Controls.Add(label5);
            Controls.Add(listBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button5);
            Controls.Add(textBox2);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(numericUpDown1);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sosial anket və sorğu proqramı";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private NumericUpDown numericUpDown1;
        private Label label3;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private GroupBox groupBox2;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private RadioButton radioButton6;
        private RadioButton radioButton7;
        private GroupBox groupBox3;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private GroupBox groupBox4;
        private RadioButton radioButton8;
        private RadioButton radioButton9;
        private RadioButton radioButton10;
        private Button button1;
        private Label label4;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private TextBox textBox2;
        private Button button5;
        private Button button2;
        private Button button3;
        private ListBox listBox1;
        private Label label5;
        private Button button4;
    }
}
