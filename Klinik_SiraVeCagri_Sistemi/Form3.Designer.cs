namespace HastaKayitSistemi
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvHastalar = new System.Windows.Forms.DataGridView();
            this.btnOncelikli = new System.Windows.Forms.Button();
            this.btnCagir = new System.Windows.Forms.Button();
            this.btnTamamla = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblSaat = new System.Windows.Forms.Label();
            this.lblSiraNo = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvHastalar
            // 
            this.dgvHastalar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHastalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHastalar.Location = new System.Drawing.Point(16, 91);
            this.dgvHastalar.Margin = new System.Windows.Forms.Padding(4);
            this.dgvHastalar.Name = "dgvHastalar";
            this.dgvHastalar.RowHeadersWidth = 51;
            this.dgvHastalar.Size = new System.Drawing.Size(416, 578);
            this.dgvHastalar.TabIndex = 0;
            this.dgvHastalar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHastalar_CellContentClick);
            // 
            // btnOncelikli
            // 
            this.btnOncelikli.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnOncelikli.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold);
            this.btnOncelikli.Location = new System.Drawing.Point(1335, 613);
            this.btnOncelikli.Margin = new System.Windows.Forms.Padding(4);
            this.btnOncelikli.Name = "btnOncelikli";
            this.btnOncelikli.Size = new System.Drawing.Size(293, 39);
            this.btnOncelikli.TabIndex = 1;
            this.btnOncelikli.Text = "Öncelikli Çağır";
            this.btnOncelikli.UseVisualStyleBackColor = true;
            this.btnOncelikli.Click += new System.EventHandler(this.btnOncelikli_Click);
            // 
            // btnCagir
            // 
            this.btnCagir.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold);
            this.btnCagir.Location = new System.Drawing.Point(1035, 613);
            this.btnCagir.Margin = new System.Windows.Forms.Padding(4);
            this.btnCagir.Name = "btnCagir";
            this.btnCagir.Size = new System.Drawing.Size(269, 39);
            this.btnCagir.TabIndex = 2;
            this.btnCagir.Text = "Sonraki Hastayı Çağır";
            this.btnCagir.UseVisualStyleBackColor = true;
            this.btnCagir.Click += new System.EventHandler(this.btnCagir_Click);
            // 
            // btnTamamla
            // 
            this.btnTamamla.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold);
            this.btnTamamla.Location = new System.Drawing.Point(1655, 613);
            this.btnTamamla.Margin = new System.Windows.Forms.Padding(4);
            this.btnTamamla.Name = "btnTamamla";
            this.btnTamamla.Size = new System.Drawing.Size(256, 39);
            this.btnTamamla.TabIndex = 3;
            this.btnTamamla.Text = "Muayene Tamamlandı";
            this.btnTamamla.UseVisualStyleBackColor = true;
            this.btnTamamla.Click += new System.EventHandler(this.btnTamamla_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell Nova", 17F, System.Drawing.FontStyle.Bold);
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(726, 32);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(488, 37);
            this.label1.TabIndex = 4;
            this.label1.Text = " Doktor / Sekreter Çağrı Paneli";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox1.Controls.Add(this.lblDurum);
            this.groupBox1.Controls.Add(this.lblSaat);
            this.groupBox1.Controls.Add(this.lblSiraNo);
            this.groupBox1.Controls.Add(this.lblAdSoyad);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lbl1);
            this.groupBox1.Font = new System.Drawing.Font("Rockwell Nova", 15F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1035, 91);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(846, 442);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Çağrılan Hasta";
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Rockwell Nova", 11F);
            this.lblDurum.Location = new System.Drawing.Point(216, 290);
            this.lblDurum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(0, 23);
            this.lblDurum.TabIndex = 7;
            // 
            // lblSaat
            // 
            this.lblSaat.AutoSize = true;
            this.lblSaat.Font = new System.Drawing.Font("Rockwell Nova", 11F);
            this.lblSaat.Location = new System.Drawing.Point(211, 215);
            this.lblSaat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(0, 23);
            this.lblSaat.TabIndex = 6;
            // 
            // lblSiraNo
            // 
            this.lblSiraNo.AutoSize = true;
            this.lblSiraNo.Font = new System.Drawing.Font("Rockwell Nova", 11F);
            this.lblSiraNo.Location = new System.Drawing.Point(216, 142);
            this.lblSiraNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSiraNo.Name = "lblSiraNo";
            this.lblSiraNo.Size = new System.Drawing.Size(0, 23);
            this.lblSiraNo.TabIndex = 5;
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Rockwell Nova", 11F);
            this.lblAdSoyad.Location = new System.Drawing.Point(211, 71);
            this.lblAdSoyad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(0, 23);
            this.lblAdSoyad.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label4.Font = new System.Drawing.Font("Rockwell Nova", 13F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(20, 290);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 28);
            this.label4.TabIndex = 3;
            this.label4.Text = "Durum            :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label3.Font = new System.Drawing.Font("Rockwell Nova", 13F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(19, 215);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(172, 28);
            this.label3.TabIndex = 2;
            this.label3.Text = "Saat                 :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label2.Font = new System.Drawing.Font("Rockwell Nova", 13F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(19, 142);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "Sıra No           :";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lbl1.Font = new System.Drawing.Font("Rockwell Nova", 13F, System.Drawing.FontStyle.Bold);
            this.lbl1.Location = new System.Drawing.Point(19, 71);
            this.lbl1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(169, 28);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Ad Soyad       :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Rockwell Nova", 14F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(16, 58);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(178, 31);
            this.label5.TabIndex = 6;
            this.label5.Text = "Hasta Listesi";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 841);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnOncelikli);
            this.Controls.Add(this.dgvHastalar);
            this.Controls.Add(this.btnCagir);
            this.Controls.Add(this.btnTamamla);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form3";
            this.Text = " Doktor / Sekreter Çağrı Paneli";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHastalar;
        private System.Windows.Forms.Button btnOncelikli;
        private System.Windows.Forms.Button btnCagir;
        private System.Windows.Forms.Button btnTamamla;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Label lblSiraNo;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.Label label5;
    }
}