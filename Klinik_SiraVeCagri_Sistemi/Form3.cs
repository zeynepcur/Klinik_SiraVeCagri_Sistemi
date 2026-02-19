using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HastaKayitSistemi
{
    public partial class Form3 : Form
    {
        int hastaId = -1;
        Form4 beklemeForm;
        public Form3()
        {
            InitializeComponent();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Listele();
        }
        void Listele()
        {
            using (var con = Database.Baglan())
            {
                con.Open();

                string sql = "SELECT Id, SiraNo, Ad, Soyad, Oncelikli FROM Hastalar WHERE Tamamlandi = 0 ORDER BY Oncelikli DESC, SiraNo ASC";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHastalar.DataSource = dt;
                con.Close();
            }
        }
        private void btnOncelikli_Click(object sender, EventArgs e)
        {
            using (var con = Database.Baglan())
            {
                con.Open();

                SQLiteCommand cmd = new SQLiteCommand(@"
            SELECT Id, Ad, Soyad, SiraNo, Oncelikli
            FROM Hastalar
            WHERE Tamamlandi = 0 AND Cagrildi = 0
            ORDER BY Oncelikli DESC, SiraNo ASC
            LIMIT 1", con);

                SQLiteDataReader dr = cmd.ExecuteReader();

                if (!dr.Read())
                {
                    MessageBox.Show("Bekleyen hasta yok");
                    dr.Close();  
                    return;
                }

                hastaId = Convert.ToInt32(dr["Id"]);
                lblAdSoyad.Text = dr["Ad"] + " " + dr["Soyad"];
                lblSiraNo.Text = dr["SiraNo"].ToString();
                lblDurum.Text = Convert.ToInt32(dr["Oncelikli"]) == 1 ? "ÖNCELİKLİ" : "NORMAL";
                lblSaat.Text = DateTime.Now.ToString("HH:mm");

                dr.Close(); 

                SQLiteCommand update = new SQLiteCommand(@"
            UPDATE Hastalar 
            SET Cagrildi = 1, CagriSaati = @saat 
            WHERE Id = @id", con);

                update.Parameters.AddWithValue("@saat", lblSaat.Text);
                update.Parameters.AddWithValue("@id", hastaId);

                update.ExecuteNonQuery();
            }

            Listele();
        }

        private void btnCagir_Click(object sender, EventArgs e)
        { 
            using (var con = Database.Baglan())
            {
                con.Open();

                SQLiteCommand cmd = new SQLiteCommand(@"
            SELECT Id, Ad, Soyad, SiraNo, Oncelikli
            FROM Hastalar
            WHERE Tamamlandi = 0 AND Cagrildi = 0
            ORDER BY Oncelikli DESC, SiraNo ASC
            LIMIT 1", con);

                SQLiteDataReader dr = cmd.ExecuteReader();

                if (!dr.Read())
                {
                    MessageBox.Show("Bekleyen hasta yok");
                    dr.Close();   
                    return;
                }

                hastaId = Convert.ToInt32(dr["Id"]);
                lblAdSoyad.Text = dr["Ad"] + " " + dr["Soyad"];
                lblSiraNo.Text = dr["SiraNo"].ToString();
                lblDurum.Text = Convert.ToInt32(dr["Oncelikli"]) == 1 ? "ÖNCELİKLİ" : "NORMAL";
                lblSaat.Text = DateTime.Now.ToString("HH:mm");

                dr.Close(); 

                SQLiteCommand update = new SQLiteCommand(@"
            UPDATE Hastalar 
            SET Cagrildi = 1, CagriSaati = @saat 
            WHERE Id = @id", con);

                update.Parameters.AddWithValue("@saat", lblSaat.Text);
                update.Parameters.AddWithValue("@id", hastaId);

                update.ExecuteNonQuery(); 
            }

            Listele();
        }
        private void btnTamamla_Click(object sender, EventArgs e)
        {
            if (hastaId <= 0)
            {
                MessageBox.Show("Tamamlanacak hasta seçilmedi");
                return;
            }

            using (var con = Database.Baglan())
            {
                con.Open();

                SQLiteCommand kontrol = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Hastalar WHERE Id = @id AND Tamamlandi = 0", con);
                kontrol.Parameters.AddWithValue("@id", hastaId);

                int varMi = Convert.ToInt32(kontrol.ExecuteScalar());
                if (varMi == 0)
                {
                    MessageBox.Show("Bu hasta zaten tamamlandı");
                    hastaId = -1;
                    return;
                }
                SQLiteCommand cmd = new SQLiteCommand(
                     "UPDATE Hastalar SET Tamamlandi = 1 WHERE Id = @id", con);
                cmd.Parameters.AddWithValue("@id", hastaId);
                cmd.ExecuteNonQuery();
            }

            hastaId = -1;
            lblAdSoyad.Text = "-";
            lblSiraNo.Text = "-";
            lblDurum.Text = "-";
            lblSaat.Text = "-";

            Listele();
        }  
       private void dgvHastalar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (dgvHastalar.CurrentRow == null)
                    return;

                DataGridViewRow satir = dgvHastalar.CurrentRow;
                hastaId = Convert.ToInt32(satir.Cells["Id"].Value);
                lblAdSoyad.Text = satir.Cells["Ad"].Value + " " + satir.Cells["Soyad"].Value;
                lblSiraNo.Text = satir.Cells["SiraNo"].Value.ToString();
                lblDurum.Text = Convert.ToInt32(satir.Cells["Oncelikli"].Value) == 1 ? "ÖNCELİKLİ" : "NORMAL";
                lblSaat.Text = DateTime.Now.ToString("HH:mm");
            }

        }
    }
}

