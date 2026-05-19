using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace stoktakipuygulaması
{
    public partial class Form1 : Form
    {
        private string dbPath = "stok.db";
        private SQLiteConnection conn;

        // === RENK PALETİ ===
        Color bg1 = Color.FromArgb(8, 8, 18);
        Color bg2 = Color.FromArgb(14, 14, 26);
        Color bg3 = Color.FromArgb(22, 22, 38);
        Color bg4 = Color.FromArgb(30, 30, 52);
        Color cyan = Color.FromArgb(0, 210, 255);
        Color yesil = Color.FromArgb(0, 200, 110);
        Color kirmizi = Color.FromArgb(255, 50, 90);
        Color sari = Color.FromArgb(255, 195, 0);
        Color mor = Color.FromArgb(140, 70, 255);
        Color beyaz = Color.FromArgb(225, 225, 245);
        Color gri = Color.FromArgb(90, 90, 125);
        Color kenar = Color.FromArgb(35, 35, 60);

        Panel pnlUrunler, pnlGiris, pnlCikis, pnlHareketler;
        DataGridView dgvUrunler, dgvHareketler;
        Label lblStatUrun, lblStatStok, lblStatDusuk, lblStatHareket;
        Button[] navBtns;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Stok & Depo Yonetim Sistemi";
            this.Size = new Size(1280, 780);
            this.MinimumSize = new Size(1100, 680);
            this.BackColor = bg1;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9f);

            VeritabaniOlustur();
            ArayuzOlustur();
            VerileriYukle();
        }

        void VeritabaniOlustur()
        {
            conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;");
            conn.Open();
            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS Urunler (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT," +
                "Ad TEXT NOT NULL," +
                "Kategori TEXT," +
                "Stok INTEGER DEFAULT 0," +
                "MinStok INTEGER DEFAULT 5," +
                "Fiyat REAL DEFAULT 0," +
                "Aciklama TEXT," +
                "Tarih DATETIME DEFAULT CURRENT_TIMESTAMP);" +
                "CREATE TABLE IF NOT EXISTS Hareketler (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT," +
                "UrunId INTEGER," +
                "UrunAd TEXT," +
                "Tip TEXT," +
                "Miktar INTEGER," +
                "Aciklama TEXT," +
                "Tarih DATETIME DEFAULT CURRENT_TIMESTAMP);";
            cmd.ExecuteNonQuery();
        }

        SQLiteCommand Komut(string sql)
        {
            SQLiteCommand c = conn.CreateCommand();
            c.CommandText = sql;
            return c;
        }

        void ArayuzOlustur()
        {
            // ====== HEADER ======
            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 65;
            pnlHeader.BackColor = bg2;
            pnlHeader.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Sol gradient çizgi
                LinearGradientBrush lgb = new LinearGradientBrush(
                    new Point(0, 64), new Point(pnlHeader.Width, 64),
                    cyan, mor);
                g.FillRectangle(lgb, 0, 63, pnlHeader.Width, 2);

                // Logo kutusu
                Rectangle logoRect = new Rectangle(16, 12, 42, 42);
                LinearGradientBrush logoBrush = new LinearGradientBrush(logoRect, cyan, mor, 135f);
                g.FillRectangle(logoBrush, logoRect);

                Font fLogo = new Font("Segoe UI", 20f, FontStyle.Bold);
                g.DrawString("S", fLogo, Brushes.White, 22, 14);

                // Başlık
                Font fTitle = new Font("Segoe UI", 14f, FontStyle.Bold);
                g.DrawString("StokYonetim", fTitle, new SolidBrush(beyaz), 68, 13);
                Font fSub = new Font("Segoe UI", 8f);
                g.DrawString("Mega Bilgisayar Tic.Ltd.Sti — Depo Yonetim Sistemi", fSub, new SolidBrush(gri), 70, 38);

                // Sağ bilgi
                Font fDurum = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                string tarih = DateTime.Now.ToString("dd.MM.yyyy  HH:mm");
                SizeF sz = g.MeasureString(tarih, fDurum);
                g.DrawString(tarih, fDurum, new SolidBrush(gri), pnlHeader.Width - sz.Width - 120, 22);

                Font fBagli = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                g.FillEllipse(new SolidBrush(yesil), pnlHeader.Width - 108, 26, 8, 8);
                g.DrawString("Bagli", fBagli, new SolidBrush(yesil), pnlHeader.Width - 96, 20);
            };
            this.Controls.Add(pnlHeader);
            pnlHeader.BringToFront();

            // ====== SIDEBAR ======
            Panel pnlSidebar = new Panel();
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 210;
            pnlSidebar.BackColor = bg2;
            pnlSidebar.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(bg3), 209, 0, 1, pnlSidebar.Height);
                Font f = new Font("Segoe UI", 7f, FontStyle.Bold);
                e.Graphics.DrawString("ANA MENU", f, new SolidBrush(gri), 20, 18);
            };
            this.Controls.Add(pnlSidebar);

            // Nav butonları
            string[] labels = { "Urunler", "Stok Giris", "Stok Cikis", "Hareketler" };
            string[] icons = { "■", "▲", "▼", "≡" };
            Color[] navColors = { cyan, yesil, kirmizi, mor };
            navBtns = new Button[4];

            for (int i = 0; i < labels.Length; i++)
            {
                int idx = i;
                Panel navItem = new Panel();
                navItem.Size = new Size(210, 50);
                navItem.Location = new Point(0, 44 + i * 54);
                navItem.BackColor = i == 0 ? bg3 : Color.Transparent;
                navItem.Cursor = Cursors.Hand;
                navItem.Tag = i;

                // Sol çizgi indicator
                Panel indicator = new Panel();
                indicator.Size = new Size(3, 50);
                indicator.Location = new Point(0, 0);
                indicator.BackColor = i == 0 ? navColors[i] : Color.Transparent;
                navItem.Controls.Add(indicator);

                Button btn = new Button();
                btn.Text = icons[i] + "   " + labels[i];
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = bg3;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(20, 0, 0, 0);
                btn.Size = new Size(207, 50);
                btn.Location = new Point(3, 0);
                btn.Font = new Font("Segoe UI", 9.5f, i == 0 ? FontStyle.Bold : FontStyle.Regular);
                btn.ForeColor = i == 0 ? navColors[i] : gri;
                btn.BackColor = Color.Transparent;
                btn.Cursor = Cursors.Hand;
                btn.Tag = new object[] { idx, navColors[idx], indicator, navItem };
                btn.Click += NavBtn_Click;
                navBtns[i] = btn;
                navItem.Controls.Add(btn);
                pnlSidebar.Controls.Add(navItem);
            }

            // Alt kullanıcı bilgisi
            Panel pnlUser = new Panel();
            pnlUser.Dock = DockStyle.Bottom;
            pnlUser.Height = 60;
            pnlUser.BackColor = bg3;
            pnlUser.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(kenar), 0, 0, pnlUser.Width, 1);
                Rectangle avatarRect = new Rectangle(15, 15, 32, 32);
                LinearGradientBrush avBrush = new LinearGradientBrush(avatarRect, cyan, mor, 135f);
                e.Graphics.FillEllipse(avBrush, avatarRect);
                Font fAv = new Font("Segoe UI", 12f, FontStyle.Bold);
                e.Graphics.DrawString("A", fAv, Brushes.White, 22, 17);
                Font fName = new Font("Segoe UI", 9f, FontStyle.Bold);
                e.Graphics.DrawString("Admin", fName, new SolidBrush(beyaz), 54, 16);
                Font fRole = new Font("Segoe UI", 7.5f);
                e.Graphics.DrawString("Yonetici", fRole, new SolidBrush(gri), 54, 33);
            };
            pnlSidebar.Controls.Add(pnlUser);

            // ====== MAIN ======
            Panel pnlMain = new Panel();
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.BackColor = bg1;
            pnlMain.Padding = new Padding(24, 20, 24, 20);
            this.Controls.Add(pnlMain);
            pnlMain.BringToFront();

            // ====== STAT KARTLARI ======
            string[] statLabels = { "TOPLAM URUN", "TOPLAM STOK", "KRITIK STOK", "ISLEM SAYISI" };
            Color[] statColors = { cyan, yesil, sari, mor };
            string[] statIcons = { "■", "●", "▲", "≡" };
            Label[] statVals = new Label[4];

            Panel pnlStats = new Panel();
            pnlStats.Size = new Size(980, 95);
            pnlStats.Location = new Point(0, 0);
            pnlStats.BackColor = Color.Transparent;
            pnlMain.Controls.Add(pnlStats);

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Panel card = new Panel();
                card.Size = new Size(234, 88);
                card.Location = new Point(i * 248, 0);
                card.BackColor = bg2;
                card.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Border
                    Pen borderPen = new Pen(kenar, 1);
                    g.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);

                    // Sol renkli şerit
                    g.FillRectangle(new SolidBrush(statColors[idx]), 0, 0, 3, card.Height);

                    // İkon arka plan
                    Rectangle iconBg = new Rectangle(card.Width - 52, 18, 36, 36);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(30, statColors[idx])), iconBg);
                    Font fIcon = new Font("Segoe UI", 14f, FontStyle.Bold);
                    g.DrawString(statIcons[idx], fIcon, new SolidBrush(statColors[idx]), card.Width - 48, 22);

                    // Label
                    Font fLbl = new Font("Segoe UI", 7f, FontStyle.Bold);
                    g.DrawString(statLabels[idx], fLbl, new SolidBrush(gri), 14, 14);
                };

                Label lbl = new Label();
                lbl.AutoSize = false;
                lbl.Size = new Size(180, 40);
                lbl.Location = new Point(12, 32);
                lbl.Font = new Font("Segoe UI", 24f, FontStyle.Bold);
                lbl.ForeColor = statColors[i];
                lbl.Text = "0";
                lbl.BackColor = Color.Transparent;
                statVals[i] = lbl;
                card.Controls.Add(lbl);
                pnlStats.Controls.Add(card);
            }

            lblStatUrun = statVals[0];
            lblStatStok = statVals[1];
            lblStatDusuk = statVals[2];
            lblStatHareket = statVals[3];

            // ====== İÇERİK PANELLERİ ======
            pnlUrunler = UrunlerPanelOlustur();
            pnlUrunler.Location = new Point(0, 104);
            pnlUrunler.Size = new Size(980, 580);
            pnlMain.Controls.Add(pnlUrunler);

            pnlGiris = GirisPanelOlustur();
            pnlGiris.Location = new Point(0, 104);
            pnlGiris.Size = new Size(980, 580);
            pnlGiris.Visible = false;
            pnlMain.Controls.Add(pnlGiris);

            pnlCikis = CikisPanelOlustur();
            pnlCikis.Location = new Point(0, 104);
            pnlCikis.Size = new Size(980, 580);
            pnlCikis.Visible = false;
            pnlMain.Controls.Add(pnlCikis);

            pnlHareketler = HareketlerPanelOlustur();
            pnlHareketler.Location = new Point(0, 104);
            pnlHareketler.Size = new Size(980, 580);
            pnlHareketler.Visible = false;
            pnlMain.Controls.Add(pnlHareketler);
        }

        void NavBtn_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            object[] tag = (object[])clicked.Tag;
            int idx = (int)tag[0];
            Color clr = (Color)tag[1];

            // Tüm butonları sıfırla
            foreach (Button b in navBtns)
            {
                b.ForeColor = gri;
                b.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                Panel navItem = (Panel)b.Parent;
                navItem.BackColor = Color.Transparent;
                navItem.Controls[0].BackColor = Color.Transparent; // indicator
            }

            // Seçili butonu güncelle
            clicked.ForeColor = clr;
            clicked.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Panel selItem = (Panel)clicked.Parent;
            selItem.BackColor = bg3;
            selItem.Controls[0].BackColor = clr;

            pnlUrunler.Visible = idx == 0;
            pnlGiris.Visible = idx == 1;
            pnlCikis.Visible = idx == 2;
            pnlHareketler.Visible = idx == 3;

            if (idx == 0) UrunleriYukle();
            if (idx == 1) UrunComboYukle(pnlGiris);
            if (idx == 2) UrunComboYukle(pnlCikis);
            if (idx == 3) HareketleriYukle();
        }

        Panel UrunlerPanelOlustur()
        {
            Panel pnl = new Panel();
            pnl.BackColor = Color.Transparent;

            // Sol form kartı
            Panel card = new Panel();
            card.Size = new Size(305, 555);
            card.Location = new Point(0, 0);
            card.BackColor = bg2;
            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(kenar), 0, 0, card.Width - 1, card.Height - 1);
                LinearGradientBrush lgb = new LinearGradientBrush(
                    new Rectangle(0, 0, card.Width, 3), cyan, mor, LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(lgb, 0, 0, card.Width, 3);
                Font f = new Font("Segoe UI", 8f, FontStyle.Bold);
                e.Graphics.DrawString("YENI URUN EKLE", f, new SolidBrush(gri), 16, 14);
            };

            EtiketEkle("URUN ADI", 16, 35, card);
            TextBox txtAd = StilliTextBox(16, 52, 270, card);
            EtiketEkle("KATEGORI", 16, 92, card);
            ComboBox cmbKat = StilliComboBox(16, 109, 270, card);
            cmbKat.Items.AddRange(new object[] { "Elektronik", "Bilgisayar", "Telefon", "Aksesuar", "Yazici", "Ag Ekipman", "Diger" });
            EtiketEkle("BASLANGIC STOK", 16, 149, card);
            TextBox txtStok = StilliTextBox(16, 166, 128, card);
            EtiketEkle("MIN LIMIT", 158, 149, card);
            TextBox txtMin = StilliTextBox(158, 166, 128, card);
            EtiketEkle("FIYAT (TL)", 16, 206, card);
            TextBox txtFiyat = StilliTextBox(16, 223, 270, card);
            EtiketEkle("ACIKLAMA", 16, 263, card);
            TextBox txtAcik = StilliTextBox(16, 280, 270, card);

            Button btnEkle = GradyanButon("+ Urun Ekle", 16, 345, 270, card);
            btnEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text)) { Mesaj("Urun adi zorunlu!", false); return; }
                SQLiteCommand cmd = Komut("INSERT INTO Urunler (Ad, Kategori, Stok, MinStok, Fiyat, Aciklama) VALUES (@a,@k,@s,@m,@f,@ac)");
                cmd.Parameters.AddWithValue("@a", txtAd.Text.Trim());
                cmd.Parameters.AddWithValue("@k", cmbKat.Text);
                int st; cmd.Parameters.AddWithValue("@s", int.TryParse(txtStok.Text, out st) ? st : 0);
                int mn; cmd.Parameters.AddWithValue("@m", int.TryParse(txtMin.Text, out mn) ? mn : 5);
                double fi; cmd.Parameters.AddWithValue("@f", double.TryParse(txtFiyat.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out fi) ? fi : 0);
                cmd.Parameters.AddWithValue("@ac", txtAcik.Text);
                cmd.ExecuteNonQuery();
                txtAd.Text = ""; txtStok.Text = ""; txtMin.Text = ""; txtFiyat.Text = ""; txtAcik.Text = "";
                cmbKat.SelectedIndex = -1;
                VerileriYukle();
                Mesaj("Urun eklendi!", true);
            };

            pnl.Controls.Add(card);

            // Sağ tablo kartı
            Panel cardTablo = new Panel();
            cardTablo.Size = new Size(658, 555);
            cardTablo.Location = new Point(318, 0);
            cardTablo.BackColor = bg2;
            cardTablo.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(kenar), 0, 0, cardTablo.Width - 1, cardTablo.Height - 1);
                Font f = new Font("Segoe UI", 8f, FontStyle.Bold);
                e.Graphics.DrawString("STOK LISTESI", f, new SolidBrush(gri), 16, 14);
            };

            // Arama kutusu
            Panel pnlArama = new Panel();
            pnlArama.Size = new Size(624, 34);
            pnlArama.Location = new Point(16, 34);
            pnlArama.BackColor = bg3;
            pnlArama.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(kenar), 0, 0, pnlArama.Width - 1, pnlArama.Height - 1);
                Font f = new Font("Segoe UI", 10f);
                e.Graphics.DrawString("🔍", f, new SolidBrush(gri), 8, 7);
            };
            cardTablo.Controls.Add(pnlArama);

            TextBox txtArama = new TextBox();
            txtArama.Text = "Urun ara...";
            txtArama.ForeColor = gri;
            txtArama.Size = new Size(590, 28);
            txtArama.Location = new Point(28, 4);
            txtArama.BackColor = bg3;
            txtArama.BorderStyle = BorderStyle.None;
            txtArama.Font = new Font("Segoe UI", 9.5f);
            txtArama.ForeColor = gri;
            txtArama.GotFocus += (s, e) => { if (txtArama.Text == "Urun ara...") { txtArama.Text = ""; txtArama.ForeColor = beyaz; } };
            txtArama.LostFocus += (s, e) => { if (txtArama.Text == "") { txtArama.Text = "Urun ara..."; txtArama.ForeColor = gri; } };
            txtArama.TextChanged += (s, e) => { if (txtArama.Text != "Urun ara...") UrunleriYukle(txtArama.Text); };
            pnlArama.Controls.Add(txtArama);

            dgvUrunler = StilliGrid(16, 80, 624, 420, cardTablo);
            dgvUrunler.Columns.Add("Id", "ID");
            dgvUrunler.Columns.Add("Ad", "Urun Adi");
            dgvUrunler.Columns.Add("Kategori", "Kategori");
            dgvUrunler.Columns.Add("Stok", "Stok");
            dgvUrunler.Columns.Add("Min", "Min");
            dgvUrunler.Columns.Add("Fiyat", "Fiyat");
            dgvUrunler.Columns.Add("Durum", "Durum");
            dgvUrunler.Columns[0].Visible = false;
            dgvUrunler.Columns[1].Width = 185;
            dgvUrunler.Columns[2].Width = 110;
            dgvUrunler.Columns[3].Width = 55;
            dgvUrunler.Columns[4].Width = 45;
            dgvUrunler.Columns[5].Width = 85;
            dgvUrunler.Columns[6].Width = 90;

            Button btnSil = RenkliButon("Urunu Sil", kirmizi, 16, 512, 200, cardTablo);
            btnSil.Click += (s, e) =>
            {
                if (dgvUrunler.SelectedRows.Count == 0) { Mesaj("Lutfen bir urun secin!", false); return; }
                object id = dgvUrunler.SelectedRows[0].Cells["Id"].Value;
                string ad = dgvUrunler.SelectedRows[0].Cells["Ad"].Value?.ToString();
                if (MessageBox.Show("\"" + ad + "\" silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Komut("DELETE FROM Urunler WHERE Id=" + id).ExecuteNonQuery();
                    VerileriYukle();
                    Mesaj("Urun silindi.", true);
                }
            };

            pnl.Controls.Add(cardTablo);
            return pnl;
        }

        Panel GirisPanelOlustur()
        {
            Panel pnl = new Panel();
            pnl.BackColor = Color.Transparent;

            Panel card = new Panel();
            card.Size = new Size(460, 450);
            card.Location = new Point(0, 0);
            card.BackColor = bg2;
            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(kenar), 0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.FillRectangle(new SolidBrush(yesil), 0, 0, card.Width, 3);
                Font f = new Font("Segoe UI", 8f, FontStyle.Bold);
                e.Graphics.DrawString("STOK GIRIS KAYDI", f, new SolidBrush(gri), 18, 14);
                Font fDesc = new Font("Segoe UI", 8f);
                e.Graphics.DrawString("Depoya giren urunleri buradan kayit edin.", fDesc, new SolidBrush(gri), 18, 30);
            };

            EtiketEkle("URUN SEC", 18, 55, card);
            ComboBox cmbUrun = StilliComboBox(18, 72, 420, card);
            EtiketEkle("GIRIS MIKTARI", 18, 115, card);
            TextBox txtMiktar = StilliTextBox(18, 132, 420, card);
            EtiketEkle("TEDARIKCI / KAYNAK", 18, 175, card);
            TextBox txtTed = StilliTextBox(18, 192, 420, card);
            EtiketEkle("ACIKLAMA / NOT", 18, 235, card);
            TextBox txtAcik = StilliTextBox(18, 252, 420, card);

            Button btnKaydet = RenkliButon("Stok Girisi Kaydet", yesil, 18, 330, 420, card);
            btnKaydet.Click += (s, e) =>
            {
                if (cmbUrun.SelectedItem == null) { Mesaj("Urun secin!", false); return; }
                int mkt;
                if (!int.TryParse(txtMiktar.Text, out mkt) || mkt < 1) { Mesaj("Gecerli miktar girin!", false); return; }
                ComboItem item = (ComboItem)cmbUrun.SelectedItem;
                SQLiteCommand cmd = Komut("UPDATE Urunler SET Stok = Stok + @m WHERE Id = @id");
                cmd.Parameters.AddWithValue("@m", mkt);
                cmd.Parameters.AddWithValue("@id", item.Value);
                cmd.ExecuteNonQuery();
                SQLiteCommand cmd2 = Komut("INSERT INTO Hareketler (UrunId, UrunAd, Tip, Miktar, Aciklama) VALUES (@uid,@uad,'GIRIS',@m,@ac)");
                cmd2.Parameters.AddWithValue("@uid", item.Value);
                cmd2.Parameters.AddWithValue("@uad", item.Text.Split('(')[0].Trim());
                cmd2.Parameters.AddWithValue("@m", mkt);
                cmd2.Parameters.AddWithValue("@ac", txtTed.Text + (txtAcik.Text.Length > 0 ? " — " + txtAcik.Text : ""));
                cmd2.ExecuteNonQuery();
                txtMiktar.Text = ""; txtTed.Text = ""; txtAcik.Text = "";
                cmbUrun.SelectedIndex = -1;
                VerileriYukle();
                UrunComboYukle(pnlGiris);
                Mesaj(mkt + " adet giris yapildi!", true);
            };

            pnl.Controls.Add(card);
            return pnl;
        }

        Panel CikisPanelOlustur()
        {
            Panel pnl = new Panel();
            pnl.BackColor = Color.Transparent;

            Panel card = new Panel();
            card.Size = new Size(460, 450);
            card.Location = new Point(0, 0);
            card.BackColor = bg2;
            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(kenar), 0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.FillRectangle(new SolidBrush(kirmizi), 0, 0, card.Width, 3);
                Font f = new Font("Segoe UI", 8f, FontStyle.Bold);
                e.Graphics.DrawString("STOK CIKIS KAYDI", f, new SolidBrush(gri), 18, 14);
                Font fDesc = new Font("Segoe UI", 8f);
                e.Graphics.DrawString("Depodan cikan urunleri buradan kayit edin.", fDesc, new SolidBrush(gri), 18, 30);
            };

            EtiketEkle("URUN SEC", 18, 55, card);
            ComboBox cmbUrun = StilliComboBox(18, 72, 420, card);
            EtiketEkle("CIKIS MIKTARI", 18, 115, card);
            TextBox txtMiktar = StilliTextBox(18, 132, 420, card);
            EtiketEkle("TESLIM ALAN / DEPARTMAN", 18, 175, card);
            TextBox txtAlan = StilliTextBox(18, 192, 420, card);
            EtiketEkle("ACIKLAMA / NOT", 18, 235, card);
            TextBox txtAcik = StilliTextBox(18, 252, 420, card);

            Button btnKaydet = RenkliButon("Stok Cikisi Kaydet", kirmizi, 18, 330, 420, card);
            btnKaydet.Click += (s, e) =>
            {
                if (cmbUrun.SelectedItem == null) { Mesaj("Urun secin!", false); return; }
                int mkt;
                if (!int.TryParse(txtMiktar.Text, out mkt) || mkt < 1) { Mesaj("Gecerli miktar girin!", false); return; }
                ComboItem item = (ComboItem)cmbUrun.SelectedItem;
                long mevcut = Convert.ToInt64(Komut("SELECT Stok FROM Urunler WHERE Id=" + item.Value).ExecuteScalar());
                if (mkt > mevcut) { Mesaj("Yetersiz stok! Mevcut: " + mevcut, false); return; }
                SQLiteCommand cmd = Komut("UPDATE Urunler SET Stok = Stok - @m WHERE Id = @id");
                cmd.Parameters.AddWithValue("@m", mkt);
                cmd.Parameters.AddWithValue("@id", item.Value);
                cmd.ExecuteNonQuery();
                SQLiteCommand cmd2 = Komut("INSERT INTO Hareketler (UrunId, UrunAd, Tip, Miktar, Aciklama) VALUES (@uid,@uad,'CIKIS',@m,@ac)");
                cmd2.Parameters.AddWithValue("@uid", item.Value);
                cmd2.Parameters.AddWithValue("@uad", item.Text.Split('(')[0].Trim());
                cmd2.Parameters.AddWithValue("@m", mkt);
                cmd2.Parameters.AddWithValue("@ac", txtAlan.Text + (txtAcik.Text.Length > 0 ? " — " + txtAcik.Text : ""));
                cmd2.ExecuteNonQuery();
                txtMiktar.Text = ""; txtAlan.Text = ""; txtAcik.Text = "";
                cmbUrun.SelectedIndex = -1;
                VerileriYukle();
                UrunComboYukle(pnlCikis);
                Mesaj(mkt + " adet cikis yapildi!", true);
            };

            pnl.Controls.Add(card);
            return pnl;
        }

        Panel HareketlerPanelOlustur()
        {
            Panel pnl = new Panel();
            pnl.BackColor = bg2;
            pnl.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(kenar), 0, 0, pnl.Width - 1, pnl.Height - 1);
                Font f = new Font("Segoe UI", 8f, FontStyle.Bold);
                e.Graphics.DrawString("TUM STOK HAREKETLERI", f, new SolidBrush(gri), 16, 14);
            };

            dgvHareketler = StilliGrid(16, 40, 940, 510, pnl);
            dgvHareketler.Columns.Add("Id", "ID");
            dgvHareketler.Columns.Add("UrunAd", "Urun Adi");
            dgvHareketler.Columns.Add("Tip", "Islem");
            dgvHareketler.Columns.Add("Miktar", "Miktar");
            dgvHareketler.Columns.Add("Aciklama", "Aciklama");
            dgvHareketler.Columns.Add("Tarih", "Tarih & Saat");
            dgvHareketler.Columns[0].Visible = false;
            dgvHareketler.Columns[1].Width = 230;
            dgvHareketler.Columns[2].Width = 80;
            dgvHareketler.Columns[3].Width = 70;
            dgvHareketler.Columns[4].Width = 330;
            dgvHareketler.Columns[5].Width = 180;

            return pnl;
        }

        void VerileriYukle() { UrunleriYukle(); StatYukle(); }

        void UrunleriYukle(string arama = "")
        {
            if (dgvUrunler == null) return;
            dgvUrunler.Rows.Clear();
            string sql = "SELECT Id, Ad, Kategori, Stok, MinStok, Fiyat FROM Urunler";
            if (!string.IsNullOrWhiteSpace(arama))
                sql += " WHERE Ad LIKE '%" + arama + "%' OR Kategori LIKE '%" + arama + "%'";
            sql += " ORDER BY Ad";
            SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow row in dt.Rows)
            {
                int stok = Convert.ToInt32(row["Stok"]);
                int min = Convert.ToInt32(row["MinStok"]);
                double fiyat = Convert.ToDouble(row["Fiyat"]);
                string durum = stok <= min ? "KRITIK" : stok <= min * 2 ? "DUSUK" : "NORMAL";
                int idx = dgvUrunler.Rows.Add(row["Id"], row["Ad"], row["Kategori"], stok, min,
                    fiyat > 0 ? "TL " + fiyat.ToString("N2") : "—", durum);
                DataGridViewRow r = dgvUrunler.Rows[idx];
                if (stok <= min) r.DefaultCellStyle.ForeColor = kirmizi;
                else if (stok <= min * 2) r.DefaultCellStyle.ForeColor = sari;
                else r.DefaultCellStyle.ForeColor = yesil;
            }
        }

        void HareketleriYukle()
        {
            if (dgvHareketler == null) return;
            dgvHareketler.Rows.Clear();
            SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT Id, UrunAd, Tip, Miktar, Aciklama, Tarih FROM Hareketler ORDER BY Tarih DESC", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow row in dt.Rows)
            {
                int idx = dgvHareketler.Rows.Add(row["Id"], row["UrunAd"], row["Tip"], row["Miktar"], row["Aciklama"], row["Tarih"]);
                dgvHareketler.Rows[idx].DefaultCellStyle.ForeColor =
                    row["Tip"].ToString() == "GIRIS" ? yesil : kirmizi;
            }
        }

        void StatYukle()
        {
            if (lblStatUrun == null) return;
            lblStatUrun.Text = Komut("SELECT COUNT(*) FROM Urunler").ExecuteScalar().ToString();
            lblStatStok.Text = Komut("SELECT COALESCE(SUM(Stok),0) FROM Urunler").ExecuteScalar().ToString();
            lblStatDusuk.Text = Komut("SELECT COUNT(*) FROM Urunler WHERE Stok <= MinStok").ExecuteScalar().ToString();
            lblStatHareket.Text = Komut("SELECT COUNT(*) FROM Hareketler").ExecuteScalar().ToString();
        }

        void UrunComboYukle(Panel hedefPanel)
        {
            SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT Id, Ad, Stok FROM Urunler ORDER BY Ad", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (Control c in hedefPanel.Controls)
            {
                if (c is Panel)
                {
                    Panel p = (Panel)c;
                    foreach (Control cc in p.Controls)
                    {
                        if (cc is ComboBox)
                        {
                            ComboBox cmb = (ComboBox)cc;
                            cmb.Items.Clear();
                            foreach (DataRow row in dt.Rows)
                                cmb.Items.Add(new ComboItem
                                {
                                    Text = row["Ad"].ToString() + " (Stok: " + row["Stok"].ToString() + ")",
                                    Value = Convert.ToInt32(row["Id"])
                                });
                            break;
                        }
                    }
                }
            }
        }

        // ====== YARDIMCI METODLAR ======
        TextBox StilliTextBox(int x, int y, int w, Panel parent)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Size = new Size(w, 30);
            txt.BackColor = bg3;
            txt.ForeColor = beyaz;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 9.5f);
            parent.Controls.Add(txt);
            return txt;
        }

        ComboBox StilliComboBox(int x, int y, int w, Panel parent)
        {
            ComboBox cmb = new ComboBox();
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(w, 30);
            cmb.BackColor = bg3;
            cmb.ForeColor = beyaz;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Font = new Font("Segoe UI", 9.5f);
            parent.Controls.Add(cmb);
            return cmb;
        }

        DataGridView StilliGrid(int x, int y, int w, int h, Panel parent)
        {
            DataGridView dgv = new DataGridView();
            dgv.Location = new Point(x, y);
            dgv.Size = new Size(w, h);
            dgv.BackgroundColor = bg3;
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.Font = new Font("Segoe UI", 9f);
            dgv.DefaultCellStyle.BackColor = bg3;
            dgv.DefaultCellStyle.ForeColor = beyaz;
            dgv.DefaultCellStyle.SelectionBackColor = bg4;
            dgv.DefaultCellStyle.SelectionForeColor = cyan;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = bg2;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = gri;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.GridColor = kenar;
            dgv.RowTemplate.Height = 38;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 32);
            parent.Controls.Add(dgv);
            return dgv;
        }

        Button GradyanButon(string text, int x, int y, int w, Panel parent)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, 40);
            btn.BackColor = cyan;
            btn.ForeColor = Color.Black;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            parent.Controls.Add(btn);
            return btn;
        }

        Button RenkliButon(string text, Color renk, int x, int y, int w, Panel parent)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, 40);
            btn.BackColor = renk;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            parent.Controls.Add(btn);
            return btn;
        }

        void EtiketEkle(string text, int x, int y, Panel parent)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 7f, FontStyle.Bold);
            lbl.ForeColor = gri;
            lbl.BackColor = Color.Transparent;
            parent.Controls.Add(lbl);
        }

        void Mesaj(string text, bool basari)
        {
            MessageBox.Show(text, basari ? "Basarili" : "Hata",
                MessageBoxButtons.OK,
                basari ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (conn != null) conn.Close();
            base.OnFormClosing(e);
        }
    }

    public class ComboItem
    {
        public string Text { get; set; }
        public object Value { get; set; }
        public override string ToString() { return Text; }
    }
}