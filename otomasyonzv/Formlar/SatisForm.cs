using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class SatisForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;

        public SatisForm()
        {
            InitializeComponent();
        }

        private void SatisForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable musteriler = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(musteriler);
                    }
                }
                musteriler.Columns.Add("Gosterim", typeof(string), "Ad + ' ' + Soyad");
                cmbMusteri.DisplayMember = "Gosterim";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = musteriler;
                cmbMusteri.SelectedIndex = -1;

                DataTable calisanlar = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Calisan_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(calisanlar);
                    }
                }
                cmbCalisan.DisplayMember = "AdSoyad";
                cmbCalisan.ValueMember = "CalisanID";
                cmbCalisan.DataSource = calisanlar;
                cmbCalisan.SelectedIndex = -1;

                cmbOdeme.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void SatislariListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Satis_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            dgvSatis.DataSource = tablo;
            dgvSatis.Columns["MusteriID"].Visible = false;
            dgvSatis.Columns["CalisanID"].Visible = false;
            dgvSatis.Columns["SatisID"].HeaderText = "No";
            dgvSatis.Columns["SatisID"].FillWeight = 52;
            dgvSatis.Columns["Musteri"].HeaderText = "Müşteri";
            dgvSatis.Columns["Musteri"].FillWeight = 135;
            dgvSatis.Columns["Calisan"].HeaderText = "Çalışan";
            dgvSatis.Columns["Calisan"].FillWeight = 118;
            dgvSatis.Columns["OdemeTuru"].HeaderText = "Ödeme Türü";
            dgvSatis.Columns["OdemeTuru"].FillWeight = 116;
            dgvSatis.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
            dgvSatis.Columns["ToplamTutar"].FillWeight = 118;
            dgvSatis.Columns["ToplamTutar"].DefaultCellStyle.Format = "N2";
            dgvSatis.Columns["ToplamTutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSatis.Columns["SatisTarihi"].HeaderText = "Satış Tarihi";
            dgvSatis.Columns["SatisTarihi"].FillWeight = 136;
            dgvSatis.ClearSelection();
            lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " satış";
        }

        private void Temizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbCalisan.SelectedIndex = -1;
            cmbOdeme.SelectedIndex = -1;
            dgvSatis.ClearSelection();
        }

        private bool BilgileriKontrolEt()
        {
            if (cmbMusteri.SelectedIndex < 0 || cmbCalisan.SelectedIndex < 0 || cmbOdeme.SelectedIndex < 0)
            {
                MessageBox.Show("Müşteri, çalışan ve ödeme türü alanlarını seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!BilgileriKontrolEt())
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Satis_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MusteriID", cmbMusteri.SelectedValue);
                        cmd.Parameters.AddWithValue("@CalisanID", cmbCalisan.SelectedValue);
                        cmd.Parameters.AddWithValue("@OdemeTuru", cmbOdeme.SelectedItem.ToString());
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
                SatislariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvSatis.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvSatis.SelectedRows[0];
            cmbMusteri.SelectedValue = satir.Cells["MusteriID"].Value;
            cmbCalisan.SelectedValue = satir.Cells["CalisanID"].Value;
            string odeme = Convert.ToString(satir.Cells["OdemeTuru"].Value);
            int odemeIndex = cmbOdeme.FindStringExact(odeme);
            if (odemeIndex >= 0)
                cmbOdeme.SelectedIndex = odemeIndex;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSatis.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!BilgileriKontrolEt())
                return;
            int satisId = Convert.ToInt32(dgvSatis.SelectedRows[0].Cells["SatisID"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Satis_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SatisID", satisId);
                        cmd.Parameters.AddWithValue("@MusteriID", cmbMusteri.SelectedValue);
                        cmd.Parameters.AddWithValue("@CalisanID", cmbCalisan.SelectedValue);
                        cmd.Parameters.AddWithValue("@OdemeTuru", cmbOdeme.SelectedItem.ToString());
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
            if (dgvSatis.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int satisId = Convert.ToInt32(dgvSatis.SelectedRows[0].Cells["SatisID"].Value);
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Satis_Sil", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SatisID", satisId);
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
