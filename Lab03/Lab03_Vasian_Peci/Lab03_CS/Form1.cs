using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab03_CS
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        bool ready = false;

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            Resize += Form1_Resize;

            buttonX.Click += buttonX_Click;
            buttonY.Click += buttonY_Click;
            buttonRivendos.Click += buttonRivendos_Click;
        }

        private void buttonRivendos_Click(object sender, EventArgs e)
        {
            Center();
        }

        private void buttonX_Click(object sender, EventArgs e)
        {
            int hapi = (int)numericHapi.Value;
            int max = ClientSize.Width - labelFTI.Width;

            labelFTI.Left = Pozicioni(labelFTI.Left, hapi, max);

            NdryshoNgjyren();
            Statusi();
        }

        private void buttonY_Click(object sender, EventArgs e)
        {
            int hapi = (int)numericHapi.Value;
            int max = ClientSize.Height - labelFTI.Height;

            labelFTI.Top = Pozicioni(labelFTI.Top, hapi, max);

            NdryshoNgjyren();
            Statusi();
        }

        private int Pozicioni(int pozicion, int hapi, int max)
        {
            int p = pozicion + hapi;

            if (p > max)
                p = 0;

            return p;
        }

        private void NdryshoNgjyren()
        {
            int r = rnd.Next(256);
            int g = rnd.Next(256);
            int b = rnd.Next(256);

            labelFTI.ForeColor = Color.FromArgb(r, g, b);
        }

        private void Statusi()
        {
            Color c = labelFTI.ForeColor;

            string hex = "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");

            labelStatusi.Text = "X: " + labelFTI.Left + ", Y: " + labelFTI.Top + " , Ngjyra: " + hex;
        }

        private void Center()
        {
            int x = (ClientSize.Width - labelFTI.Width) / 2;
            int y = (ClientSize.Height - labelFTI.Height) / 2;

            labelFTI.Location = new Point(x, y);

            Statusi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ready = true;
            Center();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (ready && WindowState != FormWindowState.Minimized)
                Center();
        }
    }
}
