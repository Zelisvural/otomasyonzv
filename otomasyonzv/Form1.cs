using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Threading;

namespace otomasyonzv
{
    public partial class Form1 : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["Otomasyon"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_connection_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    if (connection.State == ConnectionState.Open)
                    {
                        MessageBox.Show("1 saniye sonra Gratis'e yönlendirileceksiniz", "Bağlantı AÇIK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                Thread.Sleep(1000);
                AnaForm anaForm = new AnaForm();
                this.Hide();
                anaForm.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }
    }
}
