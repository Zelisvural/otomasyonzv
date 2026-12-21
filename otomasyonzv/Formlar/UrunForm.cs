using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class UrunForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;
        private int kategoriId = 0;

        public UrunForm(int kategoriId = 0)
        {
            InitializeComponent();
            this.kategoriId = kategoriId;
        }

        private void UrunForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable kategoriler = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Kategori_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(kategoriler);
                    }
                }
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = kategoriler;
                cmbKategori.SelectedIndex = -1;

                DataTable markalar = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Marka_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(markalar);
                    }
                }
                cmbMarka.DisplayMember = "MarkaAdi";
                cmbMarka.ValueMember = "MarkaID";
                cmbMarka.DataSource = markalar;
                cmbMarka.SelectedIndex = -1;

                if (kategoriId > 0)
                {
                    cmbKategori.SelectedValue = kategoriId;
                    if (cmbKategori.SelectedIndex >= 0)
                    {
                        cmbKategori.Enabled = false;
                        lblBaslik.Text = "ÜRÜNLER • " + cmbKategori.Text.ToUpper();
                        lblListeBaslik.Text = "ÜRÜN LİSTESİ • " + cmbKategori.Text.ToUpper();
                    }
                    else
                    {
                        kategoriId = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void UrunleriListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Urun_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (kategoriId > 0)
                        cmd.Parameters.AddWithValue("@KategoriID", kategoriId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            dgvUrun.DataSource = tablo;
            dgvUrun.Columns["KategoriID"].Visible = false;
            dgvUrun.Columns["MarkaID"].Visible = false;
            dgvUrun.Columns["UrunID"].HeaderText = "No";
            dgvUrun.Columns["UrunID"].FillWeight = 45;
            dgvUrun.Columns["UrunAdi"].HeaderText = "Ürün Adı";
            dgvUrun.Columns["UrunAdi"].FillWeight = 320;
            dgvUrun.Columns["Barkod"].FillWeight = 170;
            dgvUrun.Columns["KategoriAdi"].HeaderText = "Kategori";
            dgvUrun.Columns["KategoriAdi"].FillWeight = 170;
            dgvUrun.Columns["MarkaAdi"].HeaderText = "Marka";
            dgvUrun.Columns["MarkaAdi"].FillWeight = 130;
            dgvUrun.ClearSelection();
            if (kategoriId > 0)
                lblKayitSayisi.Text = "Bu kategoride " + tablo.Rows.Count + " ürün";
            else
                lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " ürün";
        }

        private void Temizle()
        {
            if (kategoriId > 0)
                cmbKategori.SelectedValue = kategoriId;
            else
                cmbKategori.SelectedIndex = -1;
            cmbMarka.SelectedIndex = -1;
            txtUrunAdi.Clear();
            txtBarkod.Clear();
            dgvUrun.ClearSelection();
        }

        private bool BilgileriAl(out int kategoriId, out int markaId)
        {
            kategoriId = 0;
            markaId = 0;
            if (cmbKategori.SelectedIndex < 0 || cmbMarka.SelectedIndex < 0 || txtUrunAdi.Text.Trim() == "" || txtBarkod.Text.Trim() == "")
            {
                MessageBox.Show("Kategori, marka, ürün adı ve barkod alanları zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            kategoriId = Convert.ToInt32(cmbKategori.SelectedValue);
            markaId = Convert.ToInt32(cmbMarka.SelectedValue);
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            int kategoriId, markaId;
            if (!BilgileriAl(out kategoriId, out markaId))
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Urun_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@KategoriID", kategoriId);
                        cmd.Parameters.AddWithValue("@MarkaID", markaId);
                        cmd.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Barkod", txtBarkod.Text.Trim());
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
                UrunleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvUrun.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvUrun.SelectedRows[0];
            cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            cmbMarka.SelectedValue = satir.Cells["MarkaID"].Value;
            txtUrunAdi.Text = Convert.ToString(satir.Cells["UrunAdi"].Value);
            txtBarkod.Text = Convert.ToString(satir.Cells["Barkod"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrun.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int kategoriId, markaId;
            if (!BilgileriAl(out kategoriId, out markaId))
                return;
            int urunId = Convert.ToInt32(dgvUrun.SelectedRows[0].Cells["UrunID"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Urun_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UrunID", urunId);
                        cmd.Parameters.AddWithValue("@KategoriID", kategoriId);
                        cmd.Parameters.AddWithValue("@MarkaID", markaId);
                        cmd.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Barkod", txtBarkod.Text.Trim());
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
            if (dgvUrun.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int urunId = Convert.ToInt32(dgvUrun.SelectedRows[0].Cells["UrunID"].Value);
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Urun_Sil", connection))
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
    }
}
