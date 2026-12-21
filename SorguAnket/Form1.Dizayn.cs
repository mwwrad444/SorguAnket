using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SorguAnket
{
    // Bu faylda yalnız GÖRÜNÜŞ var: yuvarlaq künclər, rəng keçidləri, siçan üzərinə gələndə
    // rəngin dəyişməsi, nəticələrin zolaqla çəkilməsi və sol paneldəki statistika.
    // Proqramın məntiqi (cavabın əlavə edilməsi, silinməsi, hesablanması) Form1.cs-dədir.
    public partial class Form1
    {
        // Rənglər
        static readonly Color Fon = Color.FromArgb(15, 23, 42);
        static readonly Color Kart = Color.FromArgb(30, 41, 59);
        static readonly Color Xett = Color.FromArgb(51, 65, 85);
        static readonly Color Metn = Color.FromArgb(226, 232, 240);
        static readonly Color Solgun = Color.FromArgb(148, 163, 184);
        static readonly Color Vurgu1 = Color.FromArgb(124, 58, 237);   // bənövşəyi
        static readonly Color Vurgu2 = Color.FromArgb(6, 182, 212);    // firuzəyi

        // Hər düymənin soldan sağa keçən iki rəngi
        Dictionary<Control, Color[]> duymeRengleri = new Dictionary<Control, Color[]>();

        // Siçanın hazırda üzərində olduğu element
        Control uzerinde = null;

        Font basliqFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        Font sualFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        // Forma açılanda əvvəlcə Form1_Load işləyir, sonra görünüş qurulur
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DizaynQur();
        }

        void DizaynQur()
        {
            DoubleBuffered = true;

            // Pəncərənin başlıq zolağını tünd edir (Windows 10/11)
            try
            {
                int aktiv = 1;
                DwmSetWindowAttribute(Handle, 20, ref aktiv, 4);
            }
            catch { }

            // Kartlar
            foreach (Panel p in new Panel[] { panel1, panel3, panel4, panel5, panel7 })
            {
                p.Paint += KartCek;
            }
            panel2.Paint += YanPanelCek;

            // Suallar və variant düymələri
            foreach (GroupBox g in new GroupBox[] { groupBox1, groupBox2, groupBox3, groupBox4 })
            {
                g.Paint += QrupCek;
                foreach (Control c in g.Controls)
                {
                    c.Paint += VariantCek;
                    UzerindeIzle(c);
                }
            }

            // Düymələr
            DuymeHazirla(button1, Vurgu1, Vurgu2);
            DuymeHazirla(button3, Vurgu1, Vurgu2);
            DuymeHazirla(button2, Color.FromArgb(220, 38, 38), Color.FromArgb(244, 63, 94));
            DuymeHazirla(button5, Xett, Xett);
            DuymeHazirla(button4, Kart, Kart);

            // Nəticələr: listBox1 gizlədilir, sətirləri panel6-da çəkilir
            listBox1.Visible = false;
            panel6.Paint += NeticeleriCek;
            button3.Click += (s, e) => panel6.Invalidate();

            // Cins siyahısı
            comboBox1.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox1.ItemHeight = 19;
            comboBox1.DrawItem += CinsCek;

            // Cavab əlavə ediləndə və ya silinəndə sol paneldəki rəqəmlər yenilənir
            dataGridView1.RowsAdded += (s, e) => StatistikaYenile();
            dataGridView1.RowsRemoved += (s, e) => StatistikaYenile();
            StatistikaYenile();
        }

        // ---------- Köməkçi metodlar ----------

        GraphicsPath Yuvarlaq(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        void UzerindeIzle(Control c)
        {
            c.MouseEnter += (s, e) => { uzerinde = c; c.Invalidate(); };
            c.MouseLeave += (s, e) => { uzerinde = null; c.Invalidate(); };
        }

        void DuymeHazirla(Button b, Color sol, Color sag)
        {
            duymeRengleri[b] = new Color[] { sol, sag };
            b.Paint += DuymeCek;
            UzerindeIzle(b);
        }

        // ---------- Çəkmə metodları ----------

        void KartCek(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(p.Parent.BackColor);

            Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
            using (GraphicsPath yol = Yuvarlaq(r, 12))
            using (SolidBrush firca = new SolidBrush(Kart))
            using (Pen qelem = new Pen(Xett))
            {
                g.FillPath(firca, yol);
                g.DrawPath(qelem, yol);
            }
        }

        void YanPanelCek(object sender, PaintEventArgs e)
        {
            // Sol panelin sağ kənarında rəngli nazik xətt
            Rectangle r = new Rectangle(panel2.Width - 3, 0, 3, panel2.Height);
            using (LinearGradientBrush firca = new LinearGradientBrush(r, Vurgu1, Vurgu2, 90F))
            {
                e.Graphics.FillRectangle(firca, r);
            }
        }

        void QrupCek(object sender, PaintEventArgs e)
        {
            GroupBox q = (GroupBox)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Fon);

            Rectangle r = new Rectangle(0, 0, q.Width - 1, q.Height - 1);
            using (GraphicsPath yol = Yuvarlaq(r, 12))
            using (SolidBrush firca = new SolidBrush(Kart))
            using (Pen qelem = new Pen(Xett))
            {
                g.FillPath(firca, yol);
                g.DrawPath(qelem, yol);
            }

            // Sualın mətni
            TextRenderer.DrawText(g, q.Text, q.Font, new Rectangle(16, 10, q.Width - 32, 28), Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        void VariantCek(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            bool secilib = (c is RadioButton r && r.Checked) || (c is CheckBox ch && ch.Checked);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Kart);

            Rectangle sahe = new Rectangle(0, 0, c.Width - 1, c.Height - 1);
            using (GraphicsPath yol = Yuvarlaq(sahe, c.Height / 2 - 1))
            {
                if (secilib)
                {
                    using (LinearGradientBrush firca = new LinearGradientBrush(sahe, Vurgu1, Vurgu2, 0F))
                    {
                        g.FillPath(firca, yol);
                    }
                }
                else
                {
                    using (SolidBrush firca = new SolidBrush(Fon))
                    using (Pen qelem = new Pen(uzerinde == c ? Vurgu2 : Xett))
                    {
                        g.FillPath(firca, yol);
                        g.DrawPath(qelem, yol);
                    }
                }
            }

            TextRenderer.DrawText(g, c.Text, secilib ? basliqFont : c.Font, sahe, secilib ? Color.White : Metn,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        void DuymeCek(object sender, PaintEventArgs e)
        {
            Button b = (Button)sender;
            Color sol = duymeRengleri[b][0];
            Color sag = duymeRengleri[b][1];
            if (uzerinde == b)
            {
                sol = ControlPaint.Light(sol, 0.3F);
                sag = ControlPaint.Light(sag, 0.3F);
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(b.Parent.BackColor);

            Rectangle sahe = new Rectangle(0, 0, b.Width - 1, b.Height - 1);
            using (GraphicsPath yol = Yuvarlaq(sahe, 10))
            using (LinearGradientBrush firca = new LinearGradientBrush(sahe, sol, sag, 0F))
            {
                g.FillPath(firca, yol);
            }

            TextRenderer.DrawText(g, b.Text, b.Font, sahe, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // ---------- Nəticələr ----------
        // Form1.cs nəticələri listBox1-ə yazır. listBox1 gizlidir, onun sətirləri
        // burada panel6-nın üzərində zolaqlarla çəkilir (4 sual, 2 sütunda).

        void NeticeleriCek(object sender, PaintEventArgs e)
        {
            KartCek(sender, e);
            Graphics g = e.Graphics;

            if (listBox1.Items.Count == 0)
            {
                TextRenderer.DrawText(g, "Nəticələri görmək üçün \"Nəticələri göstər\" düyməsini basın", Font,
                    panel6.ClientRectangle, Solgun, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            int sutunEn = (panel6.Width - 48) / 2;
            int sual = -1;      // neçənci sualdayıq
            int x = 0;
            int y = 0;

            foreach (object setirObj in listBox1.Items)
            {
                string metn = setirObj.ToString();
                if (metn.Trim() == "") continue;

                // Sualın mətni
                if (!metn.StartsWith(" "))
                {
                    sual++;
                    x = 16 + (sual % 2) * (sutunEn + 16);
                    y = 14 + (sual / 2) * 166;
                    TextRenderer.DrawText(g, metn, sualFont, new Rectangle(x, y, sutunEn, 38), Color.White,
                        TextFormatFlags.Left | TextFormatFlags.WordBreak);
                    y = y + 40;
                    continue;
                }

                // Variant sətri belədir: "      Instagram - 1 nəfər (33%)"
                string setir = metn.Trim();
                int ayirici = setir.LastIndexOf(" - ");
                if (ayirici < 0) continue;
                string ad = setir.Substring(0, ayirici);
                string qalan = setir.Substring(ayirici + 3);

                int faiz = 0;
                int a = qalan.IndexOf('(');
                int b = qalan.IndexOf('%');
                if (a >= 0 && b > a)
                {
                    int.TryParse(qalan.Substring(a + 1, b - a - 1), out faiz);
                }

                // Variantın adı
                TextRenderer.DrawText(g, ad, Font, new Rectangle(x, y, 90, 28), Metn,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                // Zolaq
                int zolaqSol = x + 92;
                int zolaqEn = sutunEn - 92 - 92;
                Rectangle zolaq = new Rectangle(zolaqSol, y + 9, zolaqEn, 10);
                using (GraphicsPath yol = Yuvarlaq(zolaq, 5))
                using (SolidBrush firca = new SolidBrush(Fon))
                {
                    g.FillPath(firca, yol);
                }

                int dolu = zolaqEn * faiz / 100;
                if (dolu >= 10)
                {
                    Rectangle doluSahe = new Rectangle(zolaqSol, zolaq.Y, dolu, 10);
                    using (GraphicsPath yol = Yuvarlaq(doluSahe, 5))
                    using (LinearGradientBrush firca = new LinearGradientBrush(zolaq, Vurgu1, Vurgu2, 0F))
                    {
                        g.FillPath(firca, yol);
                    }
                }

                // Say və faiz
                TextRenderer.DrawText(g, qalan, Font, new Rectangle(x + sutunEn - 90, y, 90, 28), Solgun,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

                y = y + 28;
            }
        }

        // Cins siyahısı tünd rəngdə çəkilir
        void CinsCek(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool secilib = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
            using (SolidBrush fon = new SolidBrush(secilib ? Vurgu1 : Fon))
            {
                e.Graphics.FillRectangle(fon, e.Bounds);
            }
            TextRenderer.DrawText(e.Graphics, comboBox1.Items[e.Index].ToString(), comboBox1.Font, e.Bounds, Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
        // ---------- Sol paneldəki statistika ----------

        void StatistikaYenile()
        {
            int say = dataGridView1.Rows.Count;
            label10.Text = say.ToString();

            if (say == 0)
            {
                label12.Text = "—";
                label14.Text = "0 / 0";
                return;
            }

            double cem = 0;
            int kisi = 0;
            int qadin = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                cem = cem + Convert.ToDouble(row.Cells[1].Value);
                if (row.Cells[2].Value.ToString() == "Kişi")
                {
                    kisi++;
                }
                else
                {
                    qadin++;
                }
            }

            label12.Text = (cem / say).ToString("0.0");
            label14.Text = kisi + " / " + qadin;
        }
    }
}
