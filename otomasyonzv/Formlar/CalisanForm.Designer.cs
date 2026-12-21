namespace otomasyonzv
{
    partial class CalisanForm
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
            this.maskedIseBaslama = new System.Windows.Forms.MaskedTextBox();
            this.txtMaas = new System.Windows.Forms.TextBox();
            this.txtGorev = new System.Windows.Forms.TextBox();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblIseBaslama = new System.Windows.Forms.Label();
            this.lblMaas = new System.Windows.Forms.Label();
            this.lblGorev = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.pnlVurgu = new System.Windows.Forms.Panel();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.dgvCalisan = new System.Windows.Forms.DataGridView();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalisan)).BeginInit();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.pnlUst.Controls.Add(this.lblSagBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1120, 64);
            this.pnlUst.TabIndex = 0;
            this.lblSagBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSagBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSagBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.lblSagBaslik.Location = new System.Drawing.Point(572, 20);
            this.lblSagBaslik.Name = "lblSagBaslik";
            this.lblSagBaslik.Size = new System.Drawing.Size(380, 24);
            this.lblSagBaslik.TabIndex = 1;
            this.lblSagBaslik.Text = "Gratis • Çalışan İşlemleri";
            this.lblSagBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(295, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "ÇALIŞANLAR";

            this.pnlKart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.pnlKart.Controls.Add(this.btnListele);
            this.pnlKart.Controls.Add(this.btnGuncellemeBaslat);
            this.pnlKart.Controls.Add(this.btnSil);
            this.pnlKart.Controls.Add(this.btnGuncelle);
            this.pnlKart.Controls.Add(this.btnEkle);
            this.pnlKart.Controls.Add(this.maskedIseBaslama);
            this.pnlKart.Controls.Add(this.txtMaas);
            this.pnlKart.Controls.Add(this.txtGorev);
            this.pnlKart.Controls.Add(this.txtAdSoyad);
            this.pnlKart.Controls.Add(this.lblIseBaslama);
            this.pnlKart.Controls.Add(this.lblMaas);
            this.pnlKart.Controls.Add(this.lblGorev);
            this.pnlKart.Controls.Add(this.lblAdSoyad);
            this.pnlKart.Controls.Add(this.pnlVurgu);
            this.pnlKart.Controls.Add(this.lblKartBaslik);
            this.pnlKart.Location = new System.Drawing.Point(20, 84);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(350, 410);
            this.pnlKart.TabIndex = 1;


            this.btnListele.BackColor = System.Drawing.Color.White;
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnListele.FlatAppearance.BorderSize = 1;
            this.btnListele.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnListele.Location = new System.Drawing.Point(184, 270);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(150, 36);
            this.btnListele.TabIndex = 13;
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
            this.btnGuncellemeBaslat.Location = new System.Drawing.Point(18, 310);
            this.btnGuncellemeBaslat.Name = "btnGuncellemeBaslat";
            this.btnGuncellemeBaslat.Size = new System.Drawing.Size(150, 36);
            this.btnGuncellemeBaslat.TabIndex = 14;
            this.btnGuncellemeBaslat.Text = "GÜNCELLEME BAŞLAT";
            this.btnGuncellemeBaslat.UseVisualStyleBackColor = false;
            this.btnGuncellemeBaslat.Click += new System.EventHandler(this.btnGuncellemeBaslat_Click);

            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(18, 350);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(314, 36);
            this.btnSil.TabIndex = 16;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(29)))), ((int)(((byte)(107)))));
            this.btnGuncelle.Location = new System.Drawing.Point(184, 310);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(150, 36);
            this.btnGuncelle.TabIndex = 15;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(18, 270);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(150, 36);
            this.btnEkle.TabIndex = 12;
            this.btnEkle.Text = "EKLE";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.maskedIseBaslama.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.maskedIseBaslama.HidePromptOnLeave = true;
            this.maskedIseBaslama.Location = new System.Drawing.Point(18, 221);
            this.maskedIseBaslama.Mask = "00\\.00\\.0000";
            this.maskedIseBaslama.Name = "maskedIseBaslama";
            this.maskedIseBaslama.Size = new System.Drawing.Size(314, 31);
            this.maskedIseBaslama.TabIndex = 7;

            this.txtMaas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaas.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMaas.Location = new System.Drawing.Point(18, 171);
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.Size = new System.Drawing.Size(314, 31);
            this.txtMaas.TabIndex = 5;

            this.txtGorev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGorev.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGorev.Location = new System.Drawing.Point(18, 121);
            this.txtGorev.MaxLength = 40;
            this.txtGorev.Name = "txtGorev";
            this.txtGorev.Size = new System.Drawing.Size(314, 31);
            this.txtGorev.TabIndex = 3;

            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdSoyad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdSoyad.Location = new System.Drawing.Point(18, 71);
            this.txtAdSoyad.MaxLength = 80;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(314, 31);
            this.txtAdSoyad.TabIndex = 1;

            this.lblIseBaslama.AutoSize = true;
            this.lblIseBaslama.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIseBaslama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblIseBaslama.Location = new System.Drawing.Point(18, 196);
            this.lblIseBaslama.Name = "lblIseBaslama";
            this.lblIseBaslama.Size = new System.Drawing.Size(150, 21);
            this.lblIseBaslama.TabIndex = 6;
            this.lblIseBaslama.Text = "İşe Başlama Tarihi";

            this.lblMaas.AutoSize = true;
            this.lblMaas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMaas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblMaas.Location = new System.Drawing.Point(18, 146);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Size = new System.Drawing.Size(100, 21);
            this.lblMaas.TabIndex = 4;
            this.lblMaas.Text = "Maaş (TL)";

            this.lblGorev.AutoSize = true;
            this.lblGorev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGorev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblGorev.Location = new System.Drawing.Point(18, 96);
            this.lblGorev.Name = "lblGorev";
            this.lblGorev.Size = new System.Drawing.Size(55, 21);
            this.lblGorev.TabIndex = 2;
            this.lblGorev.Text = "Görev";

            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdSoyad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(70)))), ((int)(((byte)(95)))));
            this.lblAdSoyad.Location = new System.Drawing.Point(18, 46);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(100, 21);
            this.lblAdSoyad.TabIndex = 0;
            this.lblAdSoyad.Text = "Ad Soyad";

            this.pnlVurgu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(193)))), ((int)(((byte)(25)))));
            this.pnlVurgu.Location = new System.Drawing.Point(18, 38);
            this.pnlVurgu.Name = "pnlVurgu";
            this.pnlVurgu.Size = new System.Drawing.Size(52, 4);
            this.pnlVurgu.TabIndex = 0;

            this.lblKartBaslik.AutoSize = true;
            this.lblKartBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKartBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.lblKartBaslik.Location = new System.Drawing.Point(18, 12);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(185, 25);
            this.lblKartBaslik.TabIndex = 0;
            this.lblKartBaslik.Text = "ÇALIŞAN BİLGİLERİ";

            this.dgvCalisan.AllowUserToAddRows = false;
            this.dgvCalisan.AllowUserToDeleteRows = false;
            this.dgvCalisan.AllowUserToResizeRows = false;
            this.dgvCalisan.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.dgvCalisan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCalisan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCalisan.BackgroundColor = System.Drawing.Color.White;
            this.dgvCalisan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCalisan.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.dgvCalisan.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvCalisan.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCalisan.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.dgvCalisan.ColumnHeadersHeight = 36;
            this.dgvCalisan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCalisan.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvCalisan.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvCalisan.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(48)))), ((int)(((byte)(60)))));
            this.dgvCalisan.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(216)))), ((int)(((byte)(244)))));
            this.dgvCalisan.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(48)))), ((int)(((byte)(60)))));
            this.dgvCalisan.EnableHeadersVisualStyles = false;
            this.dgvCalisan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(216)))), ((int)(((byte)(244)))));
            this.dgvCalisan.Location = new System.Drawing.Point(390, 124);
            this.dgvCalisan.MultiSelect = false;
            this.dgvCalisan.Name = "dgvCalisan";
            this.dgvCalisan.ReadOnly = true;
            this.dgvCalisan.RowHeadersVisible = false;
            this.dgvCalisan.RowTemplate.Height = 30;
            this.dgvCalisan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCalisan.Size = new System.Drawing.Size(710, 476);
            this.dgvCalisan.TabIndex = 3;

            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblKayitSayisi.Location = new System.Drawing.Point(800, 92);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(300, 22);
            this.lblKayitSayisi.TabIndex = 4;
            this.lblKayitSayisi.Text = "Toplam 0 çalışan";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListeBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(44)))), ((int)(((byte)(145)))));
            this.lblListeBaslik.Location = new System.Drawing.Point(390, 88);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(195, 25);
            this.lblListeBaslik.TabIndex = 2;
            this.lblListeBaslik.Text = "ÇALIŞAN LİSTESİ";

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1120, 620);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvCalisan);
            this.Controls.Add(this.lblListeBaslik);
            this.Controls.Add(this.pnlKart);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CalisanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gratis | Çalışanlar";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalisan)).EndInit();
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
        private System.Windows.Forms.MaskedTextBox maskedIseBaslama;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.TextBox txtGorev;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblIseBaslama;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.Label lblGorev;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.Panel pnlVurgu;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.DataGridView dgvCalisan;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.Label lblListeBaslik;
    }
}
