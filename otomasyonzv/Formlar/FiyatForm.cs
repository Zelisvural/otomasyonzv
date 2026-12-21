using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class FiyatForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;

        public FiyatForm()
        {
            InitializeComponent();
        }

        private void FiyatForm_Load(object sender, EventArgs e)
        {
            try
            {
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void UrunleriYukle()
        {
            DataTable urunler = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Urun_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(urunler);
                }
            }
            urunler.Columns.Add("Gosterim", typeof(string), "UrunAdi + ' (' + Barkod + ')'");
            cmbUrun.DisplayMember = "Gosterim";
            cmbUrun.ValueMember = "UrunID";
            cmbUrun.DataSource = urunler;
            cmbUrun.SelectedIndex = -1;
        }

        private void FiyatlariListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Fiyat_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            dgvFiyatlar.DataSource = tablo;
            dgvFiyatlar.Columns["UrunID"].Visible = false;
            dgvFiyatlar.Columns["Barkod"].Visible = false;
            dgvFiyatlar.Columns["StokAdedi"].Visible = false;
            dgvFiyatlar.Columns["KritikStok"].Visible = false;
            dgvFiyatlar.Columns["UrunAdi"].HeaderText = "Ürün Adı";
            dgvFiyatlar.Columns["UrunAdi"].FillWeight = 220;
            dgvFiyatlar.Columns["KategoriAdi"].HeaderText = "Kategori";
            dgvFiyatlar.Columns["KategoriAdi"].FillWeight = 115;
            dgvFiyatlar.Columns["MarkaAdi"].HeaderText = "Marka";
            dgvFiyatlar.Columns["MarkaAdi"].FillWeight = 95;
            dgvFiyatlar.Columns["AlisFiyati"].HeaderText = "Alış Fiyatı";
            dgvFiyatlar.Columns["AlisFiyati"].FillWeight = 95;
            dgvFiyatlar.Columns["AlisFiyati"].DefaultCellStyle.Format = "N2";
            dgvFiyatlar.Columns["AlisFiyati"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvFiyatlar.Columns["SatisFiyati"].HeaderText = "Satış Fiyatı";
            dgvFiyatlar.Columns["SatisFiyati"].FillWeight = 95;
            dgvFiyatlar.Columns["SatisFiyati"].DefaultCellStyle.Format = "N2";
            dgvFiyatlar.Columns["SatisFiyati"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvFiyatlar.Columns["StokDurumu"].HeaderText = "Stok Durumu";
            dgvFiyatlar.Columns["StokDurumu"].FillWeight = 135;
            dgvFiyatlar.ClearSelection();
            lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " fiyat";
        }

        private void Temizle()
        {
            cmbUrun.SelectedIndex = -1;
            txtAlisFiyati.Clear();
            txtSatisFiyati.Clear();
            dgvFiyatlar.ClearSelection();
        }

        private static bool FiyatCoz(string metin, out decimal deger)
        {
            string s = metin.Trim();
            int sonVirgul = s.LastIndexOf(',');
            int sonNokta = s.LastIndexOf('.');
            if (sonVirgul > sonNokta)
                s = s.Replace(".", "").Replace(',', '.');
            else if (sonNokta > sonVirgul)
                s = s.Replace(",", "");
            return decimal.TryParse(s, NumberStyles.Number & ~NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out deger);
        }

        private bool BilgileriAl(out int urunId, out decimal alisFiyati, out decimal satisFiyati)
        {
            urunId = 0;
            alisFiyati = 0;
            satisFiyati = 0;
            if (cmbUrun.SelectedIndex < 0 || txtAlisFiyati.Text.Trim() == "" || txtSatisFiyati.Text.Trim() == "")
            {
                MessageBox.Show("Ürün, alış fiyatı ve satış fiyatı alanları zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!FiyatCoz(txtAlisFiyati.Text, out alisFiyati) || !FiyatCoz(txtSatisFiyati.Text, out satisFiyati))
            {
                MessageBox.Show("Alış fiyatı ve satış fiyatı alanlarına geçerli sayı giriniz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (alisFiyati < 0 || satisFiyati <= 0)
            {
                MessageBox.Show("Alış fiyatı negatif olamaz, satış fiyatı sıfırdan büyük olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (satisFiyati < alisFiyati)
            {
                MessageBox.Show("Satış fiyatı alış fiyatından küçük olamaz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            urunId = Convert.ToInt32(cmbUrun.SelectedValue);
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            int urunId;
            decimal alisFiyati, satisFiyati;
            if (!BilgileriAl(out urunId, out alisFiyati, out satisFiyati))
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Fiyat_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UrunID", urunId);
                        cmd.Parameters.AddWithValue("@AlisFiyati", alisFiyati);
                        cmd.Parameters.AddWithValue("@SatisFiyati", satisFiyati);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Kayıt başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                FiyatlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvFiyatlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvFiyatlar.SelectedRows[0];
            cmbUrun.SelectedValue = Convert.ToInt32(satir.Cells["UrunID"].Value);
            txtAlisFiyati.Text = Convert.ToDecimal(satir.Cells["AlisFiyati"].Value).ToString("0.00");
            txtSatisFiyati.Text = Convert.ToDecimal(satir.Cells["SatisFiyati"].Value).ToString("0.00");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvFiyatlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int urunId;
            decimal alisFiyati, satisFiyati;
            if (!BilgileriAl(out urunId, out alisFiyati, out satisFiyati))
                return;
            urunId = Convert.ToInt32(dgvFiyatlar.SelectedRows[0].Cells["UrunID"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Fiyat_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UrunID", urunId);
                        cmd.Parameters.AddWithValue("@AlisFiyati", alisFiyati);
                        cmd.Parameters.AddWithValue("@SatisFiyati", satisFiyati);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Kayıt başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvFiyatlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int urunId = Convert.ToInt32(dgvFiyatlar.SelectedRows[0].Cells["UrunID"].Value);
            DialogResult cevap = MessageBox.Show("Bu fiyat kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Fiyat_Sil", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UrunID", urunId);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Kayıt silme işlemi başarıyla gerçekleşti!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void dgvFiyatlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
                return;
            if (dgvFiyatlar.Columns[e.ColumnIndex].Name == "StokDurumu")
            {
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (e.Value.ToString() == "Kritik")
                {
                    e.Value = "Sınırlı Stok";
                    e.CellStyle.BackColor = Color.FromArgb(253, 232, 232);
                    e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                }
                else
                {
                    e.Value = "Stokta";
                    e.CellStyle.ForeColor = Color.FromArgb(30, 132, 73);
                }
                e.FormattingApplied = true;
            }
        }
    }
}
