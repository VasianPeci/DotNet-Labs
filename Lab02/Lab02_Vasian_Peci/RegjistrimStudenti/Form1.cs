using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RegjistrimStudenti
{
    public partial class Form1 : Form
    {
        private List<Studenti> studentet = new List<Studenti>();

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            FormClosing += Form1_Closing;

            textEmri.KeyPress += Shkronja_KeyPress;
            textMbiemri.KeyPress += Shkronja_KeyPress;
            textMosha.KeyPress += Numra_KeyPress;

            textEmri.Validating += Emri_Validating;
            textMbiemri.Validating += Emri_Validating;
            textEmail.Validating += Email_Validating;
            textMosha.Validating += Mosha_Validating;

            textEmri.TextChanged += FormChange;
            textMbiemri.TextChanged += FormChange;
            textEmail.TextChanged += FormChange;
            textMosha.TextChanged += FormChange;

            radioBachelor.CheckedChanged += FormChange;
            radioMaster.CheckedChanged += FormChange;
            radioDoktorature.CheckedChanged += FormChange;

            checkWeb.CheckedChanged += FormChange;
            checkDesktop.CheckedChanged += FormChange;
            checkDatabaza.CheckedChanged += FormChange;
            checkKushtet.CheckedChanged += FormChange;

            buttonRegjistro.Click += buttonRegjistro_Click;
            buttonPastro.Click += buttonPastro_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            buttonRegjistro.Enabled = false;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            AutoValidate = AutoValidate.EnableAllowFocusChange;

            buttonPastro.CausesValidation = false;
            buttonRegjistro.CausesValidation = false;

            AcceptButton = buttonRegjistro;
            CancelButton = buttonPastro;
            buttonPastro.DialogResult = DialogResult.None;

            toolTip1.SetToolTip(textEmri, "Vetem shkronja");
            toolTip1.SetToolTip(textMbiemri, "Vetem shkronja");
            toolTip1.SetToolTip(textEmail, "Vendos email-in");
            toolTip1.SetToolTip(textMosha, "16 deri ne 100");
            toolTip1.SetToolTip(radioBachelor, "Bachelor");
            toolTip1.SetToolTip(radioMaster, "Master");
            toolTip1.SetToolTip(radioDoktorature, "Doktorature");
            toolTip1.SetToolTip(checkWeb, "Interesat");
            toolTip1.SetToolTip(checkDesktop, "Interesat");
            toolTip1.SetToolTip(checkDatabaza, "Interesat");
            toolTip1.SetToolTip(checkKushtet, "Prano kushtet");

            PerditesoProgresin();
        }

        private void Shkronja_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void Numra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private bool KontrolloEmrin(string emri)
        {
            if (emri == "")
                return false;

            foreach (char c in emri)
            {
                if (!char.IsLetter(c))
                    return false;
            }

            return true;
        }

        private bool KontrolloEmail()
        {
            return Regex.IsMatch(textEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+\z");
        }

        private bool KontrolloMoshen()
        {
            int m;

            if (!int.TryParse(textMosha.Text, out m))
                return false;

            if (m < 16 || m > 100)
                return false;

            return true;
        }

        private void Emri_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (!KontrolloEmrin(txt.Text))
            {
                errorProvider1.SetError(txt, "Emri ose mbiemri jo i sakte");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(txt, "");
        }

        private void Email_Validating(object sender, CancelEventArgs e)
        {
            if (!KontrolloEmail())
            {
                errorProvider1.SetError(textEmail, "Email jo valid");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(textEmail, "");
        }

        private void Mosha_Validating(object sender, CancelEventArgs e)
        {
            if (!KontrolloMoshen())
            {
                errorProvider1.SetError(textMosha, "Mosha duhet te jete 16-100");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(textMosha, "");
        }

        private string GetNiveli()
        {
            if (radioBachelor.Checked)
                return "Bachelor";
            else if (radioMaster.Checked)
                return "Master";
            else if (radioDoktorature.Checked)
                return "Doktorature";

            return "";
        }

        private List<string> GetInteresat()
        {
            List<string> lista = new List<string>();

            if (checkWeb.Checked)
                lista.Add("Web");

            if (checkDesktop.Checked)
                lista.Add("Desktop");

            if (checkDatabaza.Checked)
                lista.Add("Databaza");

            return lista;
        }

        private void PerditesoProgresin()
        {
            int nr = 0;

            if (KontrolloEmrin(textEmri.Text))
                nr++;

            if (KontrolloEmrin(textMbiemri.Text))
                nr++;

            if (KontrolloEmail())
                nr++;

            if (KontrolloMoshen())
                nr++;

            if (GetNiveli() != "")
                nr++;

            if (GetInteresat().Count >= 2)
                nr++;

            if (checkKushtet.Checked)
                nr++;

            int p = nr * 100 / 7;

            progressBar1.Value = p;
            labelProgresi.Text = "Plotësuar " + p + "%";
            
            if (p < 50)
                labelProgresi.ForeColor = Color.Red;
            else if (p < 100)
                labelProgresi.ForeColor = Color.Orange;
            else
                labelProgresi.ForeColor = Color.Green;

            buttonRegjistro.Enabled = checkKushtet.Checked;
        }

        private void FormChange(object sender, EventArgs e)
        {
            if (sender == textEmri && KontrolloEmrin(textEmri.Text))
                errorProvider1.SetError(textEmri, "");

            if (sender == textMbiemri && KontrolloEmrin(textMbiemri.Text))
                errorProvider1.SetError(textMbiemri, "");

            if (sender == textEmail && KontrolloEmail())
                errorProvider1.SetError(textEmail, "");

            if (sender == textMosha && KontrolloMoshen())
                errorProvider1.SetError(textMosha, "");

            if (GetNiveli() != "")
                errorProvider1.SetError(groupNiveli, "");

            if (GetInteresat().Count >= 2)
                errorProvider1.SetError(groupInteresat, "");

            if (checkKushtet.Checked)
                errorProvider1.SetError(checkKushtet, "");
            
            labelStatusi.Text = "Ne plotesim...";
            labelStatusi.ForeColor = Color.Black;

            PerditesoProgresin();
        }

        private void buttonRegjistro_Click(object sender, EventArgs e)
        {
            bool ok = ValidateChildren();

            string niveli = GetNiveli();
            List<string> interesa = GetInteresat();

            if (niveli == "")
            {
                errorProvider1.SetError(groupNiveli, "Zgjidh nivelin");
                ok = false;
            }

            if (interesa.Count < 2)
            {
                errorProvider1.SetError(groupInteresat, "Duhet minimumi 2 interesa");
                ok = false;
            }

            if (!checkKushtet.Checked)
            {
                errorProvider1.SetError(checkKushtet, "Prano kushtet");
                ok = false;
            }

            if (!ok)
            {
                labelStatusi.Text = "Regjistrimi deshtoi";
                labelStatusi.ForeColor = Color.Red;
                return;
            }

            Studenti s = new Studenti();

            s.Emri = textEmri.Text;
            s.Mbiemri = textMbiemri.Text;
            s.Email = textEmail.Text;
            s.Mosha = int.Parse(textMosha.Text);
            s.Niveli = niveli;
            s.Interesat = interesa;
            s.Kushtet = checkKushtet.Checked;

            studentet.Add(s);
            listBoxStudentet.Items.Add(s);

            ClearForm();

            labelStatusi.Text = "Studenti u regjistrua me sukses";
            labelStatusi.ForeColor = Color.Green;
        }

        private void ClearForm()
        {
            textEmri.Clear();
            textMbiemri.Clear();
            textEmail.Clear();
            textMosha.Clear();

            radioBachelor.Checked = false;
            radioMaster.Checked = false;
            radioDoktorature.Checked = false;

            checkWeb.Checked = false;
            checkDesktop.Checked = false;
            checkDatabaza.Checked = false;
            checkKushtet.Checked = false;

            PerditesoProgresin();

            textEmri.Focus();
            errorProvider1.Clear();

            labelStatusi.Text = "Ne pritje";
            labelStatusi.ForeColor = Color.Black;
        }

        private void buttonPastro_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Deshironi te pastroni formen?",
                "Konfirmim", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
                ClearForm();
        }

        private bool DataCheck()
        {
            if (textEmri.Text != "" || textMbiemri.Text != "" ||
                textEmail.Text != "" || textMosha.Text != "")
                return true;

            if (radioBachelor.Checked || radioMaster.Checked || radioDoktorature.Checked)
                return true;

            if (checkWeb.Checked || checkDesktop.Checked ||
                checkDatabaza.Checked || checkKushtet.Checked)
                return true;

            return false;
        }

        private void Form1_Closing(object sender, FormClosingEventArgs e)
        {
            if (DataCheck())
            {
                DialogResult r = MessageBox.Show(
                    "Keni te dhena te paruajtura. Deshironi te dilni?",
                    "Konfirmim", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (r == DialogResult.No)
                    e.Cancel = true;
                else
                    e.Cancel = false;
            }
            else
                e.Cancel = false;
        }
    }
}
