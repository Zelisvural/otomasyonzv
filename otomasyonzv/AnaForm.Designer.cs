namespace otomasyonzv
{
    partial class AnaForm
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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnKategoriler = new System.Windows.Forms.Button();
            this.btnUrunler = new System.Windows.Forms.Button();
            this.btnMarkalar = new System.Windows.Forms.Button();
            this.btnCalisanlar = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnSatislar = new System.Windows.Forms.Button();
            this.btnFiyatlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlFormHost = new System.Windows.Forms.Panel();
            this.pnlUst.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlFormHost.SuspendLayout();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.pnlUst.Controls.Add(this.lblSlogan);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1240, 74);
            this.pnlUst.TabIndex = 0;

            this.lblSlogan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.lblSlogan.Location = new System.Drawing.Point(656, 24);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(560, 28);
            this.lblSlogan.TabIndex = 1;
            this.lblSlogan.Text = "Güzellik ve Kişisel Bakım Mağazası";
            this.lblSlogan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(26, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(357, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "GRATİS";

            this.pnlMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.pnlMenu.Controls.Add(this.btnKategoriler);
            this.pnlMenu.Controls.Add(this.btnUrunler);
            this.pnlMenu.Controls.Add(this.btnMarkalar);
            this.pnlMenu.Controls.Add(this.btnCalisanlar);
            this.pnlMenu.Controls.Add(this.btnMusteriler);
            this.pnlMenu.Controls.Add(this.btnSatislar);
            this.pnlMenu.Controls.Add(this.btnFiyatlar);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Location = new System.Drawing.Point(0, 74);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(1240, 52);
            this.pnlMenu.TabIndex = 1;
            this.pnlMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMenu_Paint);

            this.btnKategoriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnKategoriler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKategoriler.FlatAppearance.BorderSize = 0;
            this.btnKategoriler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnKategoriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKategoriler.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKategoriler.ForeColor = System.Drawing.Color.White;
            this.btnKategoriler.Location = new System.Drawing.Point(14, 8);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Size = new System.Drawing.Size(131, 36);
            this.btnKategoriler.TabIndex = 2;
            this.btnKategoriler.Text = "KATEGORİLER";
            this.btnKategoriler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnKategoriler.UseVisualStyleBackColor = false;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);

            this.btnUrunler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnUrunler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUrunler.FlatAppearance.BorderSize = 0;
            this.btnUrunler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnUrunler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunler.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunler.ForeColor = System.Drawing.Color.White;
            this.btnUrunler.Location = new System.Drawing.Point(151, 8);
            this.btnUrunler.Name = "btnUrunler";
            this.btnUrunler.Size = new System.Drawing.Size(131, 36);
            this.btnUrunler.TabIndex = 3;
            this.btnUrunler.Text = "ÜRÜNLER";
            this.btnUrunler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUrunler.UseVisualStyleBackColor = false;
            this.btnUrunler.Click += new System.EventHandler(this.btnUrunler_Click);

            this.btnMarkalar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnMarkalar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkalar.FlatAppearance.BorderSize = 0;
            this.btnMarkalar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnMarkalar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkalar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMarkalar.ForeColor = System.Drawing.Color.White;
            this.btnMarkalar.Location = new System.Drawing.Point(288, 8);
            this.btnMarkalar.Name = "btnMarkalar";
            this.btnMarkalar.Size = new System.Drawing.Size(131, 36);
            this.btnMarkalar.TabIndex = 4;
            this.btnMarkalar.Text = "MARKALAR";
            this.btnMarkalar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMarkalar.UseVisualStyleBackColor = false;
            this.btnMarkalar.Click += new System.EventHandler(this.btnMarkalar_Click);

            this.btnCalisanlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnCalisanlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalisanlar.FlatAppearance.BorderSize = 0;
            this.btnCalisanlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnCalisanlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalisanlar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCalisanlar.ForeColor = System.Drawing.Color.White;
            this.btnCalisanlar.Location = new System.Drawing.Point(425, 8);
            this.btnCalisanlar.Name = "btnCalisanlar";
            this.btnCalisanlar.Size = new System.Drawing.Size(131, 36);
            this.btnCalisanlar.TabIndex = 5;
            this.btnCalisanlar.Text = "ÇALIŞANLAR";
            this.btnCalisanlar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCalisanlar.UseVisualStyleBackColor = false;
            this.btnCalisanlar.Click += new System.EventHandler(this.btnCalisanlar_Click);

            this.btnMusteriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnMusteriler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMusteriler.FlatAppearance.BorderSize = 0;
            this.btnMusteriler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriler.ForeColor = System.Drawing.Color.White;
            this.btnMusteriler.Location = new System.Drawing.Point(562, 8);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(131, 36);
            this.btnMusteriler.TabIndex = 6;
            this.btnMusteriler.Text = "MÜŞTERİLER";
            this.btnMusteriler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMusteriler.UseVisualStyleBackColor = false;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);

            this.btnSatislar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnSatislar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSatislar.FlatAppearance.BorderSize = 0;
            this.btnSatislar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnSatislar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatislar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSatislar.ForeColor = System.Drawing.Color.White;
            this.btnSatislar.Location = new System.Drawing.Point(699, 8);
            this.btnSatislar.Name = "btnSatislar";
            this.btnSatislar.Size = new System.Drawing.Size(131, 36);
            this.btnSatislar.TabIndex = 7;
            this.btnSatislar.Text = "SATIŞLAR";
            this.btnSatislar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSatislar.UseVisualStyleBackColor = false;
            this.btnSatislar.Click += new System.EventHandler(this.btnSatislar_Click);

            this.btnFiyatlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnFiyatlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiyatlar.FlatAppearance.BorderSize = 0;
            this.btnFiyatlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnFiyatlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiyatlar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFiyatlar.ForeColor = System.Drawing.Color.White;
            this.btnFiyatlar.Location = new System.Drawing.Point(836, 8);
            this.btnFiyatlar.Name = "btnFiyatlar";
            this.btnFiyatlar.Size = new System.Drawing.Size(131, 36);
            this.btnFiyatlar.TabIndex = 8;
            this.btnFiyatlar.Text = "FİYATLAR";
            this.btnFiyatlar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFiyatlar.UseVisualStyleBackColor = false;
            this.btnFiyatlar.Click += new System.EventHandler(this.btnFiyatlar_Click);

            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.btnCikis.Location = new System.Drawing.Point(973, 8);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(110, 36);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            this.pnlIcerik.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.pnlIcerik.Controls.Add(this.pnlFormHost);
            this.pnlIcerik.Location = new System.Drawing.Point(0, 126);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1240, 634);
            this.pnlIcerik.TabIndex = 2;

            this.pnlFormHost.BackColor = System.Drawing.Color.White;
            this.pnlFormHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFormHost.Location = new System.Drawing.Point(0, 0);
            this.pnlFormHost.Name = "pnlFormHost";
            this.pnlFormHost.Size = new System.Drawing.Size(1240, 634);
            this.pnlFormHost.TabIndex = 20;
            this.pnlFormHost.Visible = false;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1240, 760);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gratis";
            this.Shown += new System.EventHandler(this.AnaForm_Shown);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlFormHost.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnKategoriler;
        private System.Windows.Forms.Button btnUrunler;
        private System.Windows.Forms.Button btnMarkalar;
        private System.Windows.Forms.Button btnCalisanlar;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnSatislar;
        private System.Windows.Forms.Button btnFiyatlar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Panel pnlFormHost;
    }
}
