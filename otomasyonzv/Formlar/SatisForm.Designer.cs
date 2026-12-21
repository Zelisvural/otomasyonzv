namespace otomasyonzv
{
    partial class SatisForm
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
            this.lblSagBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlKart = new System.Windows.Forms.Panel();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnGuncellemeBaslat = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.cmbOdeme = new System.Windows.Forms.ComboBox();
            this.cmbCalisan = new System.Windows.Forms.ComboBox();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblOdeme = new System.Windows.Forms.Label();
            this.lblCalisan = new System.Windows.Forms.Label();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.pnlVurgu = new System.Windows.Forms.Panel();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.dgvSatis = new System.Windows.Forms.DataGridView();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatis)).BeginInit();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.pnlUst.Controls.Add(this.lblSagBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1080, 64);
            this.pnlUst.TabIndex = 0;
            this.lblSagBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSagBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSagBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.lblSagBaslik.Location = new System.Drawing.Point(532, 20);
            this.lblSagBaslik.Name = "lblSagBaslik";
            this.lblSagBaslik.Size = new System.Drawing.Size(380, 24);
            this.lblSagBaslik.TabIndex = 1;
            this.lblSagBaslik.Text = "Gratis • Satış İşlemleri";
            this.lblSagBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(240, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SATIŞLAR";

            this.pnlKart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.pnlKart.Controls.Add(this.btnListele);
            this.pnlKart.Controls.Add(this.btnGuncellemeBaslat);
            this.pnlKart.Controls.Add(this.btnSil);
            this.pnlKart.Controls.Add(this.btnGuncelle);
            this.pnlKart.Controls.Add(this.btnEkle);
            this.pnlKart.Controls.Add(this.cmbOdeme);
            this.pnlKart.Controls.Add(this.cmbCalisan);
            this.pnlKart.Controls.Add(this.cmbMusteri);
            this.pnlKart.Controls.Add(this.lblOdeme);
            this.pnlKart.Controls.Add(this.lblCalisan);
            this.pnlKart.Controls.Add(this.lblMusteri);
            this.pnlKart.Controls.Add(this.pnlVurgu);
            this.pnlKart.Controls.Add(this.lblKartBaslik);
            this.pnlKart.Location = new System.Drawing.Point(20, 84);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(350, 436);
            this.pnlKart.TabIndex = 1;


            this.btnListele.BackColor = System.Drawing.Color.White;
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnListele.FlatAppearance.BorderSize = 1;
            this.btnListele.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnListele.Location = new System.Drawing.Point(184, 238);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(150, 36);
            this.btnListele.TabIndex = 8;
            this.btnListele.Text = "LİSTELE";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            this.btnGuncellemeBaslat.BackColor = System.Drawing.Color.White;
            this.btnGuncellemeBaslat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncellemeBaslat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnGuncellemeBaslat.FlatAppearance.BorderSize = 1;
            this.btnGuncellemeBaslat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.btnGuncellemeBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncellemeBaslat.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncellemeBaslat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnGuncellemeBaslat.Location = new System.Drawing.Point(18, 282);
            this.btnGuncellemeBaslat.Name = "btnGuncellemeBaslat";
            this.btnGuncellemeBaslat.Size = new System.Drawing.Size(150, 36);
            this.btnGuncellemeBaslat.TabIndex = 9;
            this.btnGuncellemeBaslat.Text = "GÜNCELLEME BAŞLAT";
            this.btnGuncellemeBaslat.UseVisualStyleBackColor = false;
            this.btnGuncellemeBaslat.Click += new System.EventHandler(this.btnGuncellemeBaslat_Click);

            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(18, 326);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(316, 36);
            this.btnSil.TabIndex = 11;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnGuncelle.Location = new System.Drawing.Point(184, 282);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(150, 36);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(18, 238);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(150, 36);
            this.btnEkle.TabIndex = 7;
            this.btnEkle.Text = "EKLE";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.cmbOdeme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdeme.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbOdeme.FormattingEnabled = true;
            this.cmbOdeme.Items.AddRange(new object[] {
            "Nakit",
            "Kredi Kartı",
            "Havale"});
            this.cmbOdeme.Location = new System.Drawing.Point(18, 189);
            this.cmbOdeme.Name = "cmbOdeme";
            this.cmbOdeme.Size = new System.Drawing.Size(314, 31);
            this.cmbOdeme.TabIndex = 5;

            this.cmbCalisan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalisan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbCalisan.FormattingEnabled = true;
            this.cmbCalisan.Location = new System.Drawing.Point(18, 129);
            this.cmbCalisan.Name = "cmbCalisan";
            this.cmbCalisan.Size = new System.Drawing.Size(314, 31);
            this.cmbCalisan.TabIndex = 3;

            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(18, 69);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(314, 31);
            this.cmbMusteri.TabIndex = 1;

            this.lblOdeme.AutoSize = true;
            this.lblOdeme.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOdeme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblOdeme.Location = new System.Drawing.Point(18, 166);
            this.lblOdeme.Name = "lblOdeme";
            this.lblOdeme.Size = new System.Drawing.Size(95, 21);
            this.lblOdeme.TabIndex = 4;
            this.lblOdeme.Text = "Ödeme Türü";

            this.lblCalisan.AutoSize = true;
            this.lblCalisan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCalisan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblCalisan.Location = new System.Drawing.Point(18, 106);
            this.lblCalisan.Name = "lblCalisan";
            this.lblCalisan.Size = new System.Drawing.Size(55, 21);
            this.lblCalisan.TabIndex = 2;
            this.lblCalisan.Text = "Çalışan";

            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblMusteri.Location = new System.Drawing.Point(18, 46);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(68, 21);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri";

            this.pnlVurgu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.pnlVurgu.Location = new System.Drawing.Point(18, 38);
            this.pnlVurgu.Name = "pnlVurgu";
            this.pnlVurgu.Size = new System.Drawing.Size(52, 4);
            this.pnlVurgu.TabIndex = 12;

            this.lblKartBaslik.AutoSize = true;
            this.lblKartBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKartBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.lblKartBaslik.Location = new System.Drawing.Point(18, 12);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(185, 25);
            this.lblKartBaslik.TabIndex = 6;
            this.lblKartBaslik.Text = "SATIŞ BİLGİLERİ";

            this.dgvSatis.AllowUserToAddRows = false;
            this.dgvSatis.AllowUserToDeleteRows = false;
            this.dgvSatis.AllowUserToResizeRows = false;
            this.dgvSatis.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.dgvSatis.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSatis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSatis.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSatis.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.dgvSatis.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvSatis.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSatis.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.dgvSatis.ColumnHeadersHeight = 36;
            this.dgvSatis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSatis.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvSatis.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvSatis.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(48)))), ((int)(((byte)(60)))));
            this.dgvSatis.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(216)))), ((int)(((byte)(244)))));
            this.dgvSatis.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(48)))), ((int)(((byte)(60)))));
            this.dgvSatis.EnableHeadersVisualStyles = false;
            this.dgvSatis.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(216)))), ((int)(((byte)(244)))));
            this.dgvSatis.Location = new System.Drawing.Point(390, 124);
            this.dgvSatis.MultiSelect = false;
            this.dgvSatis.Name = "dgvSatis";
            this.dgvSatis.ReadOnly = true;
            this.dgvSatis.RowHeadersVisible = false;
            this.dgvSatis.RowTemplate.Height = 30;
            this.dgvSatis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatis.Size = new System.Drawing.Size(670, 416);
            this.dgvSatis.TabIndex = 3;

            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblKayitSayisi.Location = new System.Drawing.Point(760, 92);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(300, 22);
            this.lblKayitSayisi.TabIndex = 4;
            this.lblKayitSayisi.Text = "Toplam 0 satış";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListeBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.lblListeBaslik.Location = new System.Drawing.Point(390, 88);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(150, 25);
            this.lblListeBaslik.TabIndex = 2;
            this.lblListeBaslik.Text = "SATIŞ LİSTESİ";

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1080, 560);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvSatis);
            this.Controls.Add(this.lblListeBaslik);
            this.Controls.Add(this.pnlKart);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SatisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gratis | Satışlar";
            this.Load += new System.EventHandler(this.SatisForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblSagBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnGuncellemeBaslat;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ComboBox cmbOdeme;
        private System.Windows.Forms.ComboBox cmbCalisan;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblOdeme;
        private System.Windows.Forms.Label lblCalisan;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.Panel pnlVurgu;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.DataGridView dgvSatis;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.Label lblListeBaslik;
    }
}
