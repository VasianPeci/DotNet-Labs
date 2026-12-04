namespace RegjistrimStudenti
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelEmri = new Label();
            textEmri = new TextBox();
            textMbiemri = new TextBox();
            labelMbiemri = new Label();
            labelEmail = new Label();
            textEmail = new TextBox();
            textMosha = new TextBox();
            labelMosha = new Label();
            groupNiveli = new GroupBox();
            radioBachelor = new RadioButton();
            radioMaster = new RadioButton();
            radioDoktorature = new RadioButton();
            groupInteresat = new GroupBox();
            checkWeb = new CheckBox();
            checkDesktop = new CheckBox();
            checkDatabaza = new CheckBox();
            checkKushtet = new CheckBox();
            progressBar1 = new ProgressBar();
            labelProgresi = new Label();
            labelStatusi = new Label();
            buttonRegjistro = new Button();
            buttonPastro = new Button();
            listBoxStudentet = new ListBox();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            groupNiveli.SuspendLayout();
            groupInteresat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // labelEmri
            // 
            labelEmri.AutoSize = true;
            labelEmri.Location = new Point(47, 49);
            labelEmri.Name = "labelEmri";
            labelEmri.Size = new Size(48, 23);
            labelEmri.TabIndex = 0;
            labelEmri.Text = "Emri:";
            // 
            // textEmri
            // 
            textEmri.Location = new Point(119, 46);
            textEmri.Name = "textEmri";
            textEmri.Size = new Size(125, 30);
            textEmri.TabIndex = 1;
            // 
            // textMbiemri
            // 
            textMbiemri.Location = new Point(119, 105);
            textMbiemri.Name = "textMbiemri";
            textMbiemri.Size = new Size(125, 30);
            textMbiemri.TabIndex = 2;
            // 
            // labelMbiemri
            // 
            labelMbiemri.AutoSize = true;
            labelMbiemri.Location = new Point(22, 108);
            labelMbiemri.Name = "labelMbiemri";
            labelMbiemri.Size = new Size(77, 23);
            labelMbiemri.TabIndex = 3;
            labelMbiemri.Text = "Mbiemri:";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(40, 174);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(55, 23);
            labelEmail.TabIndex = 4;
            labelEmail.Text = "Email:";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(119, 171);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(125, 30);
            textEmail.TabIndex = 5;
            // 
            // textMosha
            // 
            textMosha.Location = new Point(119, 233);
            textMosha.MaxLength = 3;
            textMosha.Name = "textMosha";
            textMosha.Size = new Size(125, 30);
            textMosha.TabIndex = 6;
            // 
            // labelMosha
            // 
            labelMosha.AutoSize = true;
            labelMosha.Location = new Point(30, 236);
            labelMosha.Name = "labelMosha";
            labelMosha.Size = new Size(65, 23);
            labelMosha.TabIndex = 7;
            labelMosha.Text = "Mosha:";
            // 
            // groupNiveli
            // 
            groupNiveli.Controls.Add(radioBachelor);
            groupNiveli.Controls.Add(radioMaster);
            groupNiveli.Controls.Add(radioDoktorature);
            groupNiveli.Location = new Point(410, 46);
            groupNiveli.Name = "groupNiveli";
            groupNiveli.Size = new Size(250, 125);
            groupNiveli.TabIndex = 8;
            groupNiveli.TabStop = false;
            groupNiveli.Text = "Niveli i studimeve";
            // 
            // radioBachelor
            // 
            radioBachelor.AutoSize = true;
            radioBachelor.Location = new Point(28, 29);
            radioBachelor.Name = "radioBachelor";
            radioBachelor.Size = new Size(97, 27);
            radioBachelor.TabIndex = 9;
            radioBachelor.TabStop = true;
            radioBachelor.Text = "Bachelor";
            radioBachelor.UseVisualStyleBackColor = true;
            // 
            // radioMaster
            // 
            radioMaster.AutoSize = true;
            radioMaster.Location = new Point(28, 62);
            radioMaster.Name = "radioMaster";
            radioMaster.Size = new Size(83, 27);
            radioMaster.TabIndex = 10;
            radioMaster.TabStop = true;
            radioMaster.Text = "Master";
            radioMaster.UseVisualStyleBackColor = true;
            // 
            // radioDoktorature
            // 
            radioDoktorature.AutoSize = true;
            radioDoktorature.Location = new Point(28, 92);
            radioDoktorature.Name = "radioDoktorature";
            radioDoktorature.Size = new Size(123, 27);
            radioDoktorature.TabIndex = 11;
            radioDoktorature.TabStop = true;
            radioDoktorature.Text = "Doktorature";
            radioDoktorature.UseVisualStyleBackColor = true;
            // 
            // groupInteresat
            // 
            groupInteresat.Controls.Add(checkWeb);
            groupInteresat.Controls.Add(checkDesktop);
            groupInteresat.Controls.Add(checkDatabaza);
            groupInteresat.Location = new Point(410, 236);
            groupInteresat.Name = "groupInteresat";
            groupInteresat.Size = new Size(250, 125);
            groupInteresat.TabIndex = 12;
            groupInteresat.TabStop = false;
            groupInteresat.Text = "Interesat";
            // 
            // checkWeb
            // 
            checkWeb.AutoSize = true;
            checkWeb.Location = new Point(24, 29);
            checkWeb.Name = "checkWeb";
            checkWeb.Size = new Size(66, 27);
            checkWeb.TabIndex = 13;
            checkWeb.Text = "Web";
            checkWeb.UseVisualStyleBackColor = true;
            // 
            // checkDesktop
            // 
            checkDesktop.AutoSize = true;
            checkDesktop.Location = new Point(24, 62);
            checkDesktop.Name = "checkDesktop";
            checkDesktop.Size = new Size(94, 27);
            checkDesktop.TabIndex = 14;
            checkDesktop.Text = "Desktop";
            checkDesktop.UseVisualStyleBackColor = true;
            // 
            // checkDatabaza
            // 
            checkDatabaza.AutoSize = true;
            checkDatabaza.Location = new Point(24, 92);
            checkDatabaza.Name = "checkDatabaza";
            checkDatabaza.Size = new Size(104, 27);
            checkDatabaza.TabIndex = 15;
            checkDatabaza.Text = "Databaza";
            checkDatabaza.UseVisualStyleBackColor = true;
            // 
            // checkKushtet
            // 
            checkKushtet.AutoSize = true;
            checkKushtet.Location = new Point(419, 438);
            checkKushtet.Name = "checkKushtet";
            checkKushtet.Size = new Size(142, 27);
            checkKushtet.TabIndex = 16;
            checkKushtet.Text = "Pranoj kushtet";
            checkKushtet.UseVisualStyleBackColor = true;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(288, 530);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(125, 29);
            progressBar1.TabIndex = 17;
            // 
            // labelProgresi
            // 
            labelProgresi.AutoSize = true;
            labelProgresi.ForeColor = Color.Red;
            labelProgresi.Location = new Point(304, 504);
            labelProgresi.Name = "labelProgresi";
            labelProgresi.Size = new Size(109, 23);
            labelProgresi.TabIndex = 18;
            labelProgresi.Text = "Plotesuar 0%";
            // 
            // labelStatusi
            // 
            labelStatusi.AutoSize = true;
            labelStatusi.Location = new Point(268, 680);
            labelStatusi.Name = "labelStatusi";
            labelStatusi.Size = new Size(182, 23);
            labelStatusi.TabIndex = 19;
            labelStatusi.Text = "Ne pritje te regjistrimit";
            // 
            // buttonRegjistro
            // 
            buttonRegjistro.CausesValidation = false;
            buttonRegjistro.Enabled = false;
            buttonRegjistro.Location = new Point(179, 614);
            buttonRegjistro.Name = "buttonRegjistro";
            buttonRegjistro.Size = new Size(94, 29);
            buttonRegjistro.TabIndex = 20;
            buttonRegjistro.Text = "Regjistro";
            buttonRegjistro.UseVisualStyleBackColor = true;
            // 
            // buttonPastro
            // 
            buttonPastro.CausesValidation = false;
            buttonPastro.Location = new Point(444, 614);
            buttonPastro.Name = "buttonPastro";
            buttonPastro.Size = new Size(94, 29);
            buttonPastro.TabIndex = 21;
            buttonPastro.Text = "Pastro";
            buttonPastro.UseVisualStyleBackColor = true;
            // 
            // listBoxStudentet
            // 
            listBoxStudentet.FormattingEnabled = true;
            listBoxStudentet.Location = new Point(71, 346);
            listBoxStudentet.Name = "listBoxStudentet";
            listBoxStudentet.Size = new Size(150, 119);
            listBoxStudentet.TabIndex = 22;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(767, 808);
            Controls.Add(listBoxStudentet);
            Controls.Add(buttonPastro);
            Controls.Add(buttonRegjistro);
            Controls.Add(labelStatusi);
            Controls.Add(labelProgresi);
            Controls.Add(progressBar1);
            Controls.Add(checkKushtet);
            Controls.Add(groupInteresat);
            Controls.Add(groupNiveli);
            Controls.Add(labelMosha);
            Controls.Add(textMosha);
            Controls.Add(textEmail);
            Controls.Add(labelEmail);
            Controls.Add(labelMbiemri);
            Controls.Add(textMbiemri);
            Controls.Add(textEmri);
            Controls.Add(labelEmri);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Regjistrim Studenti";
            groupNiveli.ResumeLayout(false);
            groupNiveli.PerformLayout();
            groupInteresat.ResumeLayout(false);
            groupInteresat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelEmri;
        private TextBox textEmri;
        private TextBox textMbiemri;
        private Label labelMbiemri;
        private Label labelEmail;
        private TextBox textEmail;
        private TextBox textMosha;
        private Label labelMosha;
        private GroupBox groupNiveli;
        private RadioButton radioBachelor;
        private RadioButton radioMaster;
        private RadioButton radioDoktorature;
        private GroupBox groupInteresat;
        private CheckBox checkWeb;
        private CheckBox checkDesktop;
        private CheckBox checkDatabaza;
        private CheckBox checkKushtet;
        private ProgressBar progressBar1;
        private Label labelProgresi;
        private Label labelStatusi;
        private Button buttonRegjistro;
        private Button buttonPastro;
        private ListBox listBoxStudentet;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
