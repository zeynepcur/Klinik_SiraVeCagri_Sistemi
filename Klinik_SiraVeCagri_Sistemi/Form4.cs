using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HastaKayitSistemi
{
    public partial class Form4 : Form
    {
        Timer timer = new Timer();

        public Form4()
        {
            InitializeComponent();
        }
        private void Form4_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.ControlBox = true;
            this.WindowState = FormWindowState.Maximized;
            
            TabloKontrolEt();
            timer.Interval = 3000;
            timer.Tick += Timer_Tick;
            timer.Start();

            Listele();
            using (var con = Database.Baglan())
            {
                con.Open();

                SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Hastalar WHERE Tamamlandi = 0 AND Cagrildi = 0",
                    con
                );
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            Listele();
        }
        void TabloKontrolEt()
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
                con.Close();
            }
        }
        void Listele()
        {

            using (var con = Database.Baglan())
            {
                con.Open();
                string sqlCagrilan = @"
                    SELECT SiraNo, Ad, Soyad, Oncelikli, CagriSaati
                    FROM Hastalar
                    WHERE Cagrildi = 1 AND Tamamlandi = 0
                    ORDER BY CagriSaati DESC
                    LIMIT 1";

                SQLiteCommand cmdC = new SQLiteCommand(sqlCagrilan, con);
                SQLiteDataReader dr = cmdC.ExecuteReader();
                if (dr.Read())
                {
                    lblCagrilanAdSoyad.Text = dr["Ad"] + " " + dr["Soyad"];
                    lblCagrilanSiraNo.Text = dr["SiraNo"].ToString();
                    lblCagrilanDurum.Text = Convert.ToInt32(dr["Oncelikli"]) == 1 ? "ÖNCELİKLİ" : "NORMAL";
                    lblCagrilanSaat.Text = dr["CagriSaati"].ToString();
                }
                else
                {
                    lblCagrilanAdSoyad.Text = "-"; lblCagrilanSiraNo.Text = "-";
                    lblCagrilanDurum.Text = "-";
                    lblCagrilanSaat.Text = "-";
                }
                string sqlBekleyen = "SELECT COUNT(*) FROM Hastalar WHERE Tamamlandi = 0 AND Cagrildi = 0";
                SQLiteCommand cmdBekleyen = new SQLiteCommand(sqlBekleyen, con);
                int bekleyen = Convert.ToInt32(cmdBekleyen.ExecuteScalar());
                lblBekleyenSayisi.Text = $"Bekleyen Kişi Sayısı: {bekleyen}";

                string sqlSon5 = @"
                    SELECT SiraNo, Ad, Soyad, Oncelikli
                    FROM Hastalar
                    WHERE Tamamlandi = 0 AND Cagrildi = 0
                    ORDER BY Oncelikli DESC, SiraNo ASC
                    LIMIT 5";
                SQLiteDataAdapter daSon5 = new SQLiteDataAdapter(sqlSon5, con);
                DataTable dtSon5 = new DataTable();
                daSon5.Fill(dtSon5);

                lstSon5.Items.Clear(); foreach (DataRow row in dtSon5.Rows)
                {
                    lstSon5.Items.Add($"Sıra {row["SiraNo"]}: {row["Ad"]} {row["Soyad"]} " +
                                      $"{(Convert.ToInt32(row["Oncelikli"]) == 1 ? "(ÖNCELİKLİ)" : "")}");
                }

                con.Close();
            }
        }
        public void PauseTimer()
        {
            timer.Stop();
        }

        public void ResumeTimer()
        {
            timer.Start();
        }

        private void lstSon5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

