using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class MarkaForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;

        public MarkaForm()
        {
            InitializeComponent();
        }

        private void MarkaForm_Load(object sender, EventArgs e)
        {
        }

        private void MarkalariListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Marka_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            dgvMarka.DataSource = tablo;
            dgvMarka.Columns["MarkaID"].FillWeight = 45;
            dgvMarka.Columns["MarkaAdi"].FillWeight = 140;
            dgvMarka.Columns["Ulke"].FillWeight = 120;
            dgvMarka.ClearSelection();
            lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " marka";
        }

        private void Temizle()
        {
            txtMarkaAdi.Clear();
            txtUlke.Clear();
            dgvMarka.ClearSelection();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtMarkaAdi.Text.Trim() == "")
            {
                MessageBox.Show("Marka adı boş olamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Marka_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MarkaAdi", txtMarkaAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Ulke", txtUlke.Text.Trim());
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
                MarkalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvMarka.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvMarka.SelectedRows[0];
            txtMarkaAdi.Text = Convert.ToString(satir.Cells["MarkaAdi"].Value);
            txtUlke.Text = Convert.ToString(satir.Cells["Ulke"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMarka.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtMarkaAdi.Text.Trim() == "")
            {
                MessageBox.Show("Marka adı boş olamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int markaId = Convert.ToInt32(dgvMarka.SelectedRows[0].Cells["MarkaID"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Marka_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MarkaID", markaId);
                        cmd.Parameters.AddWithValue("@MarkaAdi", txtMarkaAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Ulke", txtUlke.Text.Trim());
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
            if (dgvMarka.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int markaId = Convert.ToInt32(dgvMarka.SelectedRows[0].Cells["MarkaID"].Value);
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Marka_Sil", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MarkaID", markaId);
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
