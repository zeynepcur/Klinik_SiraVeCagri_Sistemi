using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HastaKayitSistemi
{
    public partial class HastaKayitSistemi : Form
    {
        int siraNo = 1;
        public HastaKayitSistemi()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            if (siraNo == 1)
            TumHastalariSil();
            this.WindowState = FormWindowState.Maximized;

            txtKayitTarih.Text = DateTime.Now.ToShortDateString();
            txtKayitSaat.Text = DateTime.Now.ToShortTimeString();
            KolonlariKontrolEt();


            TabloOlustur();
            SonSiraNumarasiniAl();
        }
        void TabloOlustur()
        {
            using (var con = Database.Baglan())
            {
                con.Open();

                string sql = @"
            CREATE TABLE IF NOT EXISTS Hastalar (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Ad TEXT,
            Soyad TEXT,
            SiraNo INTEGER,
            Oncelikli INTEGER,
            Cagrildi INTEGER DEFAULT 0,
            Tamamlandi INTEGER DEFAULT 0,
            KayitSaati TEXT,
            CagriSaati TEXT
        )";

                SQLiteCommand cmd = new SQLiteCommand(sql, con);
                cmd.ExecuteNonQuery();
            }
        }

        void KolonlariKontrolEt()
        {
            using (var con = Database.Baglan())
            {
                con.Open();

                try
                {
                    new SQLiteCommand("ALTER TABLE Hastalar ADD COLUMN Cagrildi INTEGER DEFAULT 0", con).ExecuteNonQuery();
                }
                catch { }

                try
                {
                    new SQLiteCommand("ALTER TABLE Hastalar ADD COLUMN CagriSaati TEXT", con).ExecuteNonQuery();
                }
                catch { }
            }
        }
        void SonSiraNumarasiniAl()
        {
            using (var con = Database.Baglan())
            {
                con.Open();
                string sql = "SELECT IFNULL(MAX(SiraNo),0) FROM Hastalar";
                SQLiteCommand cmd = new SQLiteCommand(sql, con);
                siraNo = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
            }
        }

        private void btnSiraAl_Click(object sender, EventArgs e)
        {

            if (txtAd.Text == "" || txtSoyad.Text == "" || mtxtTC.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                return;
            }

            int yas = DateTime.Now.Year - dtpDogum.Value.Year;
            if (dtpDogum.Value > DateTime.Now.AddYears(-yas))
                yas--;

            bool oncelikli = yas >= 60;
            string durum = oncelikli ? "ÖNCELİKLİ HASTA" : "NORMAL HASTA";

            using (var con = Database.Baglan())
            {
                con.Open();
                string sql = @"INSERT INTO Hastalar
                (Ad, Soyad, SiraNo, Oncelikli, Tamamlandi, KayitSaati)
                VALUES (@ad,@soyad,@sira,@oncelik,0,@saat)";

                SQLiteCommand cmd = new SQLiteCommand(sql, con);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@sira", siraNo);
                cmd.Parameters.AddWithValue("@oncelik", oncelikli ? 1 : 0);
                cmd.Parameters.AddWithValue("@saat", txtKayitSaat.Text);

                cmd.ExecuteNonQuery();
            }
            MessageBox.Show(
               "--- HASTANE FİŞİ ---\n\n" +
               "Sıra No: " + siraNo +
               "\nAd Soyad: " + txtAd.Text + " " + txtSoyad.Text +
               "\nYaş: " + yas +
               "\nDurum: " + durum +
               "\nSaat: " + txtKayitSaat.Text,
               "Fiş",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information
             );
         
            siraNo++;

            txtAd.Clear();
            txtSoyad.Clear();
            mtxtTC.Clear();
        }
        void TumHastalariSil()
        {
            using (var con = Database.Baglan())
            {
                con.Open();
                string sqlCreate = @"
            CREATE TABLE IF NOT EXISTS Hastalar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad TEXT,
                Soyad TEXT,
                SiraNo INTEGER,
                Oncelikli INTEGER,
                Cagrildi INTEGER DEFAULT 0,
                Tamamlandi INTEGER DEFAULT 0,
                KayitSaati TEXT,
                CagriSaati TEXT
            )";
                SQLiteCommand cmdCreate = new SQLiteCommand(sqlCreate, con);
                cmdCreate.ExecuteNonQuery();
                SQLiteCommand cmdDelete = new SQLiteCommand("DELETE FROM Hastalar", con);
                cmdDelete.ExecuteNonQuery();

                con.Close();
            }
        }
        private void btnBekleme_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.Show();
        }
        private void btnDoktorPanel_Click(object sender, EventArgs e)
        {
            TabloOlustur();
            KolonlariKontrolEt();
            Form3 f3 = new Form3();
            f3.Show();
        }
    }
}


