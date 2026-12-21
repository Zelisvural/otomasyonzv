using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class AnaForm : Form
    {
        private Form aktifForm;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
            int[] ayraclar = { 148, 285, 422, 559, 696, 833, 970 };
            using (Pen kalem = new Pen(Color.FromArgb(160, 130, 200), 1F))
            {
                kalem.DashStyle = DashStyle.Dash;
                foreach (int x in ayraclar)
                    e.Graphics.DrawLine(kalem, x, 13, x, 39);
            }
        }

        private void AnaForm_Shown(object sender, EventArgs e)
        {
            FormAc(new KategoriForm());
        }

        private void FormAc(Form form)
        {
            if (aktifForm != null)
            {
                Form eski = aktifForm;
                aktifForm = null;
                eski.Close();
                eski.Dispose();
            }

            aktifForm = form;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.StartPosition = FormStartPosition.Manual;
            form.Dock = DockStyle.Fill;
            form.FormClosed += Form_Kapaninca;

            pnlFormHost.Controls.Clear();
            pnlFormHost.Controls.Add(form);
            pnlFormHost.Visible = true;
            pnlFormHost.BringToFront();
            form.Show();
            form.BringToFront();
        }

        private void Form_Kapaninca(object sender, FormClosedEventArgs e)
        {
            if (sender != aktifForm)
                return;

            Form kapanan = aktifForm;
            aktifForm = null;
            pnlFormHost.Controls.Clear();
            kapanan.Dispose();
        }

        private void btnUrunler_Click(object sender, EventArgs e)
        {
            FormAc(new UrunForm());
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            FormAc(new KategoriForm());
        }

        private void btnMarkalar_Click(object sender, EventArgs e)
        {
            FormAc(new MarkaForm());
        }

        private void btnCalisanlar_Click(object sender, EventArgs e)
        {
            FormAc(new CalisanForm());
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            FormAc(new MusteriForm());
        }

        private void btnSatislar_Click(object sender, EventArgs e)
        {
            FormAc(new SatisForm());
        }

        private void btnFiyatlar_Click(object sender, EventArgs e)
        {
            FormAc(new FiyatForm());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
                this.Close();
        }
    }
}
