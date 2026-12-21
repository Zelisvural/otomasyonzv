using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class CalisanForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;

        public CalisanForm()
        {
            InitializeComponent();
        }

        private void CalisanlariListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Calisan_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            dgvCalisan.DataSource = tablo;
            dgvCalisan.Columns["CalisanID"].HeaderText = "No";
            dgvCalisan.Columns["CalisanID"].FillWeight = 42;
            dgvCalisan.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            dgvCalisan.Columns["AdSoyad"].FillWeight = 150;
            dgvCalisan.Columns["Gorev"].HeaderText = "Görev";
            dgvCalisan.Columns["Gorev"].FillWeight = 100;
            dgvCalisan.Columns["Maas"].HeaderText = "Maaş";
            dgvCalisan.Columns["Maas"].FillWeight = 85;
            dgvCalisan.Columns["Maas"].DefaultCellStyle.Format = "N2";
            dgvCalisan.Columns["Maas"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCalisan.Columns["IseBaslamaTarihi"].HeaderText = "İşe Giriş";
            dgvCalisan.Columns["IseBaslamaTarihi"].FillWeight = 105;
            dgvCalisan.Columns["IseBaslamaTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvCalisan.Columns["IseBaslamaTarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCalisan.ClearSelection();
            lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " çalışan";
        }

        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtGorev.Clear();
            txtMaas.Clear();
            maskedIseBaslama.Clear();
            dgvCalisan.ClearSelection();
        }

        private bool BilgileriAl(out decimal maas, out DateTime iseBaslamaTarihi)
        {
            maas = 0;
            iseBaslamaTarihi = DateTime.MinValue;
            if (txtAdSoyad.Text.Trim() == "" || txtGorev.Text.Trim() == "")
            {
                MessageBox.Show("Ad soyad ve görev alanları zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtMaas.Text.Trim(), out maas) || maas < 0)
            {
                MessageBox.Show("Maaş alanına geçerli ve negatif olmayan bir sayı giriniz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!maskedIseBaslama.MaskCompleted || !DateTime.TryParseExact(maskedIseBaslama.Text, "dd.MM.yyyy", new CultureInfo("tr-TR"), DateTimeStyles.None, out iseBaslamaTarihi))
            {
                MessageBox.Show("İşe başlama tarihi alanını gg.aa.yyyy biçiminde eksiksiz giriniz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            decimal maas;
            DateTime iseBaslamaTarihi;
            if (!BilgileriAl(out maas, out iseBaslamaTarihi))
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Calisan_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AdSoyad", txtAdSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gorev", txtGorev.Text.Trim());
                        cmd.Parameters.AddWithValue("@Maas", maas);
                        cmd.Parameters.AddWithValue("@IseBaslamaTarihi", iseBaslamaTarihi);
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
                CalisanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvCalisan.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvCalisan.SelectedRows[0];
            txtAdSoyad.Text = Convert.ToString(satir.Cells["AdSoyad"].Value);
            txtGorev.Text = Convert.ToString(satir.Cells["Gorev"].Value);
            txtMaas.Text = Convert.ToDecimal(satir.Cells["Maas"].Value).ToString("0.00");
            maskedIseBaslama.Text = Convert.ToDateTime(satir.Cells["IseBaslamaTarihi"].Value).ToString("dd.MM.yyyy");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvCalisan.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal maas;
            DateTime iseBaslamaTarihi;
            if (!BilgileriAl(out maas, out iseBaslamaTarihi))
                return;
            int calisanId = Convert.ToInt32(dgvCalisan.SelectedRows[0].Cells["CalisanID"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Calisan_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CalisanID", calisanId);
                        cmd.Parameters.AddWithValue("@AdSoyad", txtAdSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gorev", txtGorev.Text.Trim());
                        cmd.Parameters.AddWithValue("@Maas", maas);
                        cmd.Parameters.AddWithValue("@IseBaslamaTarihi", iseBaslamaTarihi);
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
            if (dgvCalisan.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int calisanId = Convert.ToInt32(dgvCalisan.SelectedRows[0].Cells["CalisanID"].Value);
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Calisan_Sil", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CalisanID", calisanId);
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
    }
}
