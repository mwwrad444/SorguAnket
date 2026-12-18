using System;
using System.Windows.Forms;

namespace SorguAnket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        // GroupBox-da seçilmiş variantı (və ya variantları) qaytarır
        string Secim(GroupBox g)
        {
            string cavab = "";
            foreach (Control c in g.Controls)
            {
                if (c is RadioButton r && r.Checked)
                {
                    cavab = r.Text;
                }
                if (c is CheckBox ch && ch.Checked)
                {
                    if (cavab != "")
                    {
                        cavab = cavab + ", ";
                    }
                    cavab = cavab + ch.Text;
                }
            }
            return cavab;
        }

        // GroupBox-dakı bütün seçimləri təmizləyir
        void Temizle(GroupBox g)
        {
            foreach (Control c in g.Controls)
            {
                if (c is RadioButton r)
                {
                    r.Checked = false;
                }
                if (c is CheckBox ch)
                {
                    ch.Checked = false;
                }
            }
        }

        // Cavabı əlavə et
        private void button1_Click(object sender, EventArgs e)
        {
            string cavab1 = Secim(groupBox1);
            string cavab2 = Secim(groupBox2);
            string cavab3 = Secim(groupBox3);
            string cavab4 = Secim(groupBox4);

            if (textBox1.Text == "" || cavab1 == "" || cavab2 == "" || cavab3 == "" || cavab4 == "")
            {
                MessageBox.Show("Adınızı yazın və bütün suallara cavab verin!", "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                dataGridView1.Rows.Add(textBox1.Text, numericUpDown1.Value, comboBox1.Text,
                    cavab1, cavab2, cavab3, cavab4);

                label5.Text = "Cavab verənlərin sayı: " + dataGridView1.Rows.Count;

                textBox1.Clear();
                Temizle(groupBox1);
                Temizle(groupBox2);
                Temizle(groupBox3);
                Temizle(groupBox4);

                MessageBox.Show("Cavabınız qeydə alındı. Təşəkkür edirik!");
            }
        }

        // Seçilmiş cavabı sil
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult d = MessageBox.Show("Seçilmiş cavab silinsin?", "Sual",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                    label5.Text = "Cavab verənlərin sayı: " + dataGridView1.Rows.Count;
                }
            }
            else
            {
                MessageBox.Show("Əvvəlcə cədvəldən sətir seçin.");
            }
        }

        // Ada görə axtar
        private void button5_Click(object sender, EventArgs e)
        {
            bool tapildi = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value.ToString() == textBox2.Text)
                {
                    row.Selected = true;
                    tapildi = true;
                }
            }

            if (tapildi == false)
            {
                MessageBox.Show("Tapılmadı");
            }
        }

        // Cədvəlin verilmiş sütununda variantı neçə nəfərin seçdiyini sayır
        int Say(int sutun, string variant)
        {
            int say = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[sutun].Value.ToString().Contains(variant))
                {
                    say++;
                }
            }
            return say;
        }

        // Bir sualın nəticəsini listBox1-ə yazır
        void Netice(GroupBox g, int sutun)
        {
            int umumi = dataGridView1.Rows.Count;

            listBox1.Items.Add(g.Text);
            foreach (Control c in g.Controls)
            {
                int say = Say(sutun, c.Text);
                int faiz = say * 100 / umumi;
                listBox1.Items.Add("      " + c.Text + " - " + say + " nəfər (" + faiz + "%)");
            }
            listBox1.Items.Add("");
        }

        // Nəticələri göstər
        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Hələ heç kim cavab verməyib.");
                return;
            }

            // Suallar cədvəlin 3, 4, 5 və 6-cı sütunlarındadır
            Netice(groupBox1, 3);
            Netice(groupBox2, 4);
            Netice(groupBox3, 5);
            Netice(groupBox4, 6);
        }

        // Çıxış
        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Proqramdan çıxmaq istəyirsiniz?", "Sual",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
