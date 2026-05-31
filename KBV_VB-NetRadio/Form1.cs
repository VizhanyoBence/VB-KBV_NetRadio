using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KBV_VB_NetRadio
{
    public partial class Form1 : Form
    {
        List<Radio> radiok = new List<Radio>();

        ListBox radioLista;
        TextBox leirasBox;
        ComboBox mufajCombo;
        PictureBox logoKep;
        PictureBox radioKep;
        Button lejatszasGomb;
        Button megallitasGomb;
        Button kilepesGomb;

        TrackBar hangero;
        Label allapot;

        private IWavePlayer waveOut;
        private MediaFoundationReader reader;

        public Form1()
        {
            InitializeComponent();
            AblakBeallitas();
            VezerlokLetrehozasa();
            RadiokBetoltese();
        }

        void AblakBeallitas()
        {
            this.Text = "KBV-VB NetRadio";
            this.Width = 900;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 30, 40);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        void VezerlokLetrehozasa()
        {
            Label cim = new Label();
            cim.Text = "KBV-VB NetRadio";
            cim.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            cim.ForeColor = Color.Gold;
            cim.Location = new Point(260, 20);
            cim.Size = new Size(450, 50);
            this.Controls.Add(cim);

            logoKep = new PictureBox();
            logoKep.Location = new Point(30, 20);
            logoKep.Size = new Size(180, 90);
            logoKep.SizeMode = PictureBoxSizeMode.StretchImage;
            logoKep.BackColor = Color.White;
            this.Controls.Add(logoKep);

            Label listaFelirat = new Label();
            listaFelirat.Text = "Rádiók:";
            listaFelirat.ForeColor = Color.White;
            listaFelirat.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            listaFelirat.Location = new Point(30, 130);
            listaFelirat.Size = new Size(200, 30);
            this.Controls.Add(listaFelirat);

            radioLista = new ListBox();
            radioLista.Location = new Point(30, 165);
            radioLista.Size = new Size(260, 250);
            radioLista.Font = new Font("Segoe UI", 11);
            radioLista.SelectedIndexChanged += RadioLista_SelectedIndexChanged;
            this.Controls.Add(radioLista);

            Label mufajFelirat = new Label();
            mufajFelirat.Text = "Műfaj:";
            mufajFelirat.ForeColor = Color.White;
            mufajFelirat.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            mufajFelirat.Location = new Point(320, 130);
            mufajFelirat.Size = new Size(100, 30);
            this.Controls.Add(mufajFelirat);

            mufajCombo = new ComboBox();
            mufajCombo.Location = new Point(320, 165);
            mufajCombo.Size = new Size(220, 30);
            mufajCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            mufajCombo.SelectedIndexChanged += MufajCombo_SelectedIndexChanged;
            this.Controls.Add(mufajCombo);

            radioKep = new PictureBox();
            radioKep.Location = new Point(600, 80);
            radioKep.Size = new Size(220, 140);
            radioKep.SizeMode = PictureBoxSizeMode.StretchImage;
            radioKep.BackColor = Color.White;
            this.Controls.Add(radioKep);

            Label leirasFelirat = new Label();
            leirasFelirat.Text = "Leírás:";
            leirasFelirat.ForeColor = Color.White;
            leirasFelirat.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            leirasFelirat.Location = new Point(320, 210);
            leirasFelirat.Size = new Size(100, 30);
            this.Controls.Add(leirasFelirat);

            leirasBox = new TextBox();
            leirasBox.Location = new Point(320, 245);
            leirasBox.Size = new Size(500, 100);
            leirasBox.Multiline = true;
            leirasBox.ReadOnly = true;
            leirasBox.Enabled = false;
            leirasBox.Font = new Font("Segoe UI", 11);
            this.Controls.Add(leirasBox);

            lejatszasGomb = new Button();
            lejatszasGomb.Text = "Lejátszás";
            lejatszasGomb.Location = new Point(320, 380);
            lejatszasGomb.Size = new Size(150, 45);
            lejatszasGomb.BackColor = Color.Gold;
            lejatszasGomb.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lejatszasGomb.Click += LejatszasGomb_Click;
            this.Controls.Add(lejatszasGomb);

            megallitasGomb = new Button();
            megallitasGomb.Text = "Megállítás";
            megallitasGomb.Location = new Point(490, 380);
            megallitasGomb.Size = new Size(150, 45);
            megallitasGomb.BackColor = Color.LightGray;
            megallitasGomb.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            megallitasGomb.Click += MegallitasGomb_Click;
            this.Controls.Add(megallitasGomb);

            kilepesGomb = new Button();
            kilepesGomb.Text = "Kilépés";
            kilepesGomb.Location = new Point(660, 380);
            kilepesGomb.Size = new Size(150, 45);
            kilepesGomb.BackColor = Color.IndianRed;
            kilepesGomb.ForeColor = Color.White;
            kilepesGomb.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            kilepesGomb.Click += KilepesGomb_Click;
            this.Controls.Add(kilepesGomb);

            hangero = new TrackBar();
            hangero.Location = new Point(320, 450);
            hangero.Size = new Size(200, 45);
            hangero.Minimum = 0;
            hangero.Maximum = 100;
            hangero.Value = 50;
            hangero.Scroll += (s, e) =>
            {
                if (waveOut != null)
                    waveOut.Volume = hangero.Value / 100f;
            };
            this.Controls.Add(hangero);

            allapot = new Label();
            allapot.Text = "⏹ Leállítva";
            allapot.ForeColor = Color.White;
            allapot.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            allapot.Location = new Point(550, 455);
            allapot.Size = new Size(200, 30);
            this.Controls.Add(allapot);
        }

        void RadiokBetoltese()
        {
            radiok.Add(new Radio("Retro Rádió", "Retro", "Retró és pop slágerek.\nSzlogen: Minden idők legnagyobb slágerei.", "http://icast.connectmedia.hu/5001/live.mp3", "kepek\\Retro.png"));
            radiok.Add(new Radio("Rádió 1", "Pop", "Mai slágerek és dance zenék.\nSzlogen: Csak igazi mai sláger megy!", "http://icast.connectmedia.hu/5201/live.mp3", "kepek\\Radio1.png"));
            radiok.Add(new Radio("Petőfi Rádió", "Magyar","Magyar és külföldi popzenék.\nSzlogen: Minden magyar","https://mr-stream.connectmedia.hu/4738/mr2.mp3","kepek\\Petofi.jpg"));
            radiok.Add(new Radio("Kossuth Rádió", "Hírek", "Hírek és közéleti műsorok.\nSzlogen: A nemzet főadója", "http://mr-stream.connectmedia.hu/4736/mr1.mp3", "kepek\\kossuth.png"));
            radiok.Add(new Radio("Bartók Rádió", "Klasszikus", "Klasszikus és komolyzenei adó.\nSzlogen: A klasszikus zene rádiója", "http://mr-stream.connectmedia.hu/4741/mr3.mp3", "kepek\\Bartok.png"));
            radiok.Add(new Radio("Best FM", "Retro","Régi és új slágerek, változatos zenWék.","http://icast.connectmedia.hu/5101/live.mp3","kepek\\BestFm.jpg"));
            radioLista.DataSource = radiok;

            mufajCombo.Items.Add("Összes");

            foreach (string mufaj in radiok.Select(x => x.Mufaj).Distinct())
            {
                mufajCombo.Items.Add(mufaj);
            }

            mufajCombo.SelectedIndex = 0;

            try
            {
                logoKep.Image = Image.FromFile("kepek\\kbv_vb_lnetradio_logo.png");
            }
            catch
            {
                logoKep.Image = LetrehozLogoKep("KBV-VB", Color.Gold);
            }

            radioKep.Image = LetrehozLogoKep("Válassz rádiót", Color.LightBlue);
        }

        Bitmap LetrehozLogoKep(string szoveg, Color szin)
        {
            Bitmap bmp = new Bitmap(220, 140);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(40, 50, 65));

                using (Font font = new Font("Segoe UI", 18, FontStyle.Bold))
                using (Brush brush = new SolidBrush(szin))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;

                    g.DrawString(szoveg, font, brush, new RectangleF(0, 0, 220, 140), sf);
                }
            }

            return bmp;
        }

        void RadioLista_SelectedIndexChanged(object sender, EventArgs e)
        {
            Radio kivalasztott = radioLista.SelectedItem as Radio;

            if (kivalasztott != null)
            {
                leirasBox.Text = kivalasztott.Leiras;

                try
                {
                    radioKep.Image = Image.FromFile(kivalasztott.Kep);
                }
                catch
                {
                    radioKep.Image = LetrehozLogoKep(kivalasztott.Nev, Color.Gold);
                }
            }
        }

        void MufajCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mufaj = mufajCombo.SelectedItem.ToString();

            radioLista.DataSource = null;

            if (mufaj == "Összes")
            {
                radioLista.DataSource = radiok;
            }
            else
            {
                radioLista.DataSource = radiok.Where(x => x.Mufaj == mufaj).ToList();
            }
        }

        void LejatszasGomb_Click(object sender, EventArgs e)
        {
            Radio kivalasztott = radioLista.SelectedItem as Radio;

            if (kivalasztott == null)
            {
                MessageBox.Show("Válassz ki egy rádiót!");
                return;
            }

            try
            {
                waveOut?.Stop();
                waveOut?.Dispose();
                reader?.Dispose();

                reader = new MediaFoundationReader(kivalasztott.StreamUrl);

                waveOut = new WaveOutEvent();
                waveOut.Init(reader);
                waveOut.Volume = hangero.Value / 100f;
                waveOut.Play();

                allapot.Text = "🔴 Élő adás";
            }
            catch (Exception ex)
            {
                allapot.Text = "⚠ Hiba";
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        void MegallitasGomb_Click(object sender, EventArgs e)
        {
            waveOut?.Stop();
            waveOut?.Dispose();
            waveOut = null;

            reader?.Dispose();
            reader = null;

            allapot.Text = "⏹ Leállítva";
        }

        void KilepesGomb_Click(object sender, EventArgs e)
        {
            waveOut?.Stop();
            waveOut?.Dispose();
            reader?.Dispose();

            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            waveOut?.Stop();
            waveOut?.Dispose();
            reader?.Dispose();

            base.OnFormClosing(e);
        }
    }

    public class Radio
    {
        public string Nev { get; set; }
        public string Mufaj { get; set; }
        public string Leiras { get; set; }
        public string StreamUrl { get; set; }
        public string Kep { get; set; }

        public Radio(string nev, string mufaj, string leiras, string streamUrl, string kep)
        {
            Nev = nev;
            Mufaj = mufaj;
            Leiras = leiras;
            StreamUrl = streamUrl;
            Kep = kep;
        }

        public override string ToString()
        {
            return Nev;
        }
    }
}