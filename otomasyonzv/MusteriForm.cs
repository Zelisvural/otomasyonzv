using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace otomasyonzv
{
    public partial class MusteriForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;
        private int seciliId = 0;

        public MusteriForm()
        {
            InitializeComponent();
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable sehirler = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Sehir_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(sehirler);
                    }
                }
                cmbSehir.DisplayMember = "SehirGosterim";
                cmbSehir.ValueMember = "SehirID";
                cmbSehir.DataSource = sehirler;
                cmbSehir.SelectedIndex = -1;

                DataTable cinsiyetler = new DataTable();
                cinsiyetler.Columns.Add("CinsiyetID", typeof(int));
                cinsiyetler.Columns.Add("CinsiyetAdi", typeof(string));
                cinsiyetler.Rows.Add(1, "Kadın");
                cinsiyetler.Rows.Add(2, "Erkek");
                cmbCinsiyet.DisplayMember = "CinsiyetAdi";
                cmbCinsiyet.ValueMember = "CinsiyetID";
                cmbCinsiyet.DataSource = cinsiyetler;
                cmbCinsiyet.SelectedIndex = -1;

                ListeBosGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void ListeBosGoster()
        {
            dgvMusteri.DataSource = null;
            dgvMusteri.Visible = false;
            lblListeBos.Visible = true;
            lblKayitSayisi.Text = "Henüz listelenmedi";
        }

        private void MusterileriListele()
        {
            DataTable tablo = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Musteri_Listele", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    connection.Open();
                    da.Fill(tablo);
                }
            }
            lblListeBos.Visible = false;
            dgvMusteri.Visible = true;
            dgvMusteri.DataSource = tablo;
            dgvMusteri.Columns["SehirID"].Visible = false;
            dgvMusteri.Columns["CinsiyetID"].Visible = false;
            dgvMusteri.Columns["MusteriID"].HeaderText = "No";
            dgvMusteri.Columns["MusteriID"].FillWeight = 46;
            dgvMusteri.Columns["Ad"].FillWeight = 75;
            dgvMusteri.Columns["Soyad"].FillWeight = 75;
            dgvMusteri.Columns["Telefon"].FillWeight = 88;
            dgvMusteri.Columns["EPosta"].FillWeight = 150;
            dgvMusteri.Columns["Cinsiyet"].FillWeight = 58;
            dgvMusteri.Columns["Sehir"].FillWeight = 105;
            dgvMusteri.Columns["KayitTarihi"].FillWeight = 80;
            dgvMusteri.ClearSelection();
            lblKayitSayisi.Text = "Toplam " + tablo.Rows.Count + " müşteri";
        }

        private string TelefonNumarasi()
        {
            string rakamlar = "";
            foreach (char karakter in maskedTelefon.Text)
            {
                if (char.IsDigit(karakter))
                    rakamlar += karakter;
            }
            if (rakamlar.Length != 10)
                return "";
            return "0" + rakamlar;
        }

        private void TelefonYaz(string numara)
        {
            if (numara.Length == 11 && numara.StartsWith("0"))
                numara = numara.Substring(1);
            maskedTelefon.Text = numara;
        }

        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            maskedTelefon.Clear();
            txtEPosta.Clear();
            cmbCinsiyet.SelectedIndex = -1;
            cmbSehir.SelectedIndex = -1;
            seciliId = 0;
            lblSecili.Text = "Seçili kayıt: yok";
            dgvMusteri.ClearSelection();
        }

        private bool BilgileriKontrolEt()
        {
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" || TelefonNumarasi() == "" || cmbCinsiyet.SelectedIndex < 0 || cmbSehir.SelectedIndex < 0)
            {
                MessageBox.Show("Ad, soyad, telefon, cinsiyet ve şehir alanlarını eksiksiz doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!BilgileriKontrolEt())
                return;
            string eposta = txtEPosta.Text.Trim();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", TelefonNumarasi());
                        cmd.Parameters.AddWithValue("@EPosta", eposta == "" ? (object)DBNull.Value : eposta);
                        cmd.Parameters.AddWithValue("@CinsiyetID", cmbCinsiyet.SelectedValue);
                        cmd.Parameters.AddWithValue("@SehirID", cmbSehir.SelectedValue);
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
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvMusteri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow satir = dgvMusteri.SelectedRows[0];
            seciliId = Convert.ToInt32(satir.Cells["MusteriID"].Value);
            txtAd.Text = Convert.ToString(satir.Cells["Ad"].Value);
            txtSoyad.Text = Convert.ToString(satir.Cells["Soyad"].Value);
            TelefonYaz(Convert.ToString(satir.Cells["Telefon"].Value));
            txtEPosta.Text = Convert.ToString(satir.Cells["EPosta"].Value);
            cmbCinsiyet.SelectedValue = satir.Cells["CinsiyetID"].Value;
            cmbSehir.SelectedValue = satir.Cells["SehirID"].Value;
            lblSecili.Text = "Güncellenecek kayıt: No " + seciliId;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMusteri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!BilgileriKontrolEt())
                return;
            int musteriId = Convert.ToInt32(dgvMusteri.SelectedRows[0].Cells["MusteriID"].Value);
            string eposta = txtEPosta.Text.Trim();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Guncelle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MusteriID", musteriId);
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", TelefonNumarasi());
                        cmd.Parameters.AddWithValue("@EPosta", eposta == "" ? (object)DBNull.Value : eposta);
                        cmd.Parameters.AddWithValue("@CinsiyetID", cmbCinsiyet.SelectedValue);
                        cmd.Parameters.AddWithValue("@SehirID", cmbSehir.SelectedValue);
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
            if (dgvMusteri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int musteriId = Convert.ToInt32(dgvMusteri.SelectedRows[0].Cells["MusteriID"].Value);
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Sil", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MusteriID", musteriId);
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
