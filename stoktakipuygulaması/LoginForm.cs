using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace stoktakipuygulaması
{
    public partial class LoginForm : Form
    {
        Color bgKoyu = Color.FromArgb(10, 10, 20);
        Color bgOrta = Color.FromArgb(18, 18, 30);
        Color accent = Color.FromArgb(0, 220, 255);
        Color textAcik = Color.FromArgb(220, 220, 240);
        Color textDim = Color.FromArgb(100, 100, 140);
        Color borderRenk = Color.FromArgb(40, 40, 65);

        TextBox txtKullanici, txtSifre;

        public LoginForm()
        {
            this.Text = "Giris Yap — StokYonetim";
            this.Size = new Size(420, 520);
            this.BackColor = bgKoyu;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            ArayuzOlustur();
        }

        void ArayuzOlustur()
        {
            Panel pnlLogo = new Panel();
            pnlLogo.Size = new Size(420, 140);
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.BackColor = bgOrta;
            pnlLogo.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Font fTitle = new Font("Segoe UI", 20f, FontStyle.Bold);
                SizeF sz = g.MeasureString("StokYonetim", fTitle);
                g.DrawString("StokYonetim", fTitle, new SolidBrush(accent), (420 - sz.Width) / 2, 40);
                Font fSub = new Font("Segoe UI", 8f);
                SizeF sz2 = g.MeasureString("Mega Bilgisayar Tic.Ltd.Sti", fSub);
                g.DrawString("Mega Bilgisayar Tic.Ltd.Sti", fSub, new SolidBrush(textDim), (420 - sz2.Width) / 2, 95);
                g.DrawLine(new Pen(borderRenk), 0, 139, 420, 139);
            };
            this.Controls.Add(pnlLogo);

            Label lblKul = new Label();
            lblKul.Text = "KULLANICI ADI";
            lblKul.Location = new Point(40, 165);
            lblKul.AutoSize = true;
            lblKul.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblKul.ForeColor = textDim;
            this.Controls.Add(lblKul);

            txtKullanici = new TextBox();
            txtKullanici.Location = new Point(40, 183);
            txtKullanici.Size = new Size(334, 32);
            txtKullanici.BackColor = Color.FromArgb(28, 28, 45);
            txtKullanici.ForeColor = textAcik;
            txtKullanici.BorderStyle = BorderStyle.FixedSingle;
            txtKullanici.Font = new Font("Segoe UI", 10f);
            this.Controls.Add(txtKullanici);

            Label lblSif = new Label();
            lblSif.Text = "SIFRE";
            lblSif.Location = new Point(40, 230);
            lblSif.AutoSize = true;
            lblSif.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblSif.ForeColor = textDim;
            this.Controls.Add(lblSif);

            txtSifre = new TextBox();
            txtSifre.Location = new Point(40, 248);
            txtSifre.Size = new Size(334, 32);
            txtSifre.BackColor = Color.FromArgb(28, 28, 45);
            txtSifre.ForeColor = textAcik;
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 10f);
            txtSifre.PasswordChar = '*';
            this.Controls.Add(txtSifre);

            Button btnGiris = new Button();
            btnGiris.Text = "Giris Yap";
            btnGiris.Location = new Point(40, 320);
            btnGiris.Size = new Size(334, 44);
            btnGiris.BackColor = accent;
            btnGiris.ForeColor = Color.Black;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.Click += BtnGiris_Click;
            this.Controls.Add(btnGiris);

            Label lblBilgi = new Label();
            lblBilgi.Text = "Kullanici: admin  |  Sifre: 1234";
            lblBilgi.Location = new Point(40, 380);
            lblBilgi.AutoSize = true;
            lblBilgi.Font = new Font("Segoe UI", 8f);
            lblBilgi.ForeColor = textDim;
            this.Controls.Add(lblBilgi);
        }

        void BtnGiris_Click(object sender, EventArgs e)
        {
            if (txtKullanici.Text == "admin" && txtSifre.Text == "1234")
            {
                this.Hide();
                Form1 ana = new Form1();
                ana.FormClosed += (s, ev) => this.Close();
                ana.Show();
            }
            else
            {
                MessageBox.Show("Kullanici adi veya sifre yanlis!", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Text = "";
                txtSifre.Focus();
            }
        }
    }
}