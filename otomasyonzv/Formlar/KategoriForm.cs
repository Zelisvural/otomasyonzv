using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class KategoriForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;

        public KategoriForm()
        {
            InitializeComponent();
        }

        private void KategoriForm_Load(object sender, EventArgs e)
        {
        }

        private void KategorileriListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Kategori_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            dgvKategori.DataSource = tablo;
            dgvKategori.Columns["KategoriID"].HeaderText = "No";
            dgvKategori.Columns["KategoriID"].FillWeight = 42;
            dgvKategori.Columns["KategoriAdi"].HeaderText = "Kategori Adı";
            dgvKategori.Columns["KategoriAdi"].FillWeight = 140;
            dgvKategori.Columns["Aciklama"].FillWeight = 270;
            dgvKategori.Columns["UrunSayisi"].HeaderText = "Ürün";
            dgvKategori.Columns["UrunSayisi"].FillWeight = 55;
            dgvKategori.Columns["UrunSayisi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKategori.ClearSelection();
            lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " kategori";
        }

        private void Temizle()
        {
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            dgvKategori.ClearSelection();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtKategoriAdi.Text.Trim() == "")
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Kategori_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Aciklama", txtAciklama.Text.Trim());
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
                KategorileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvKategori.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvKategori.SelectedRows[0];
            txtKategoriAdi.Text = Convert.ToString(satir.Cells["KategoriAdi"].Value);
            txtAciklama.Text = Convert.ToString(satir.Cells["Aciklama"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKategori.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtKategoriAdi.Text.Trim() == "")
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int kategoriId = Convert.ToInt32(dgvKategori.SelectedRows[0].Cells["KategoriID"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Kategori_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@KategoriID", kategoriId);
                        cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Aciklama", txtAciklama.Text.Trim());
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
            if (dgvKategori.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int kategoriId = Convert.ToInt32(dgvKategori.SelectedRows[0].Cells["KategoriID"].Value);
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Kategori_Sil", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@KategoriID", kategoriId);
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
