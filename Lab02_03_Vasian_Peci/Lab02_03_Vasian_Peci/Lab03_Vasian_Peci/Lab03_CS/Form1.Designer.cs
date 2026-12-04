namespace Lab03_CS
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
            labelFTI = new Label();
            buttonX = new Button();
            buttonY = new Button();
            buttonRivendos = new Button();
            labelHapi = new Label();
            numericHapi = new NumericUpDown();
            labelStatusi = new Label();
            ((System.ComponentModel.ISupportInitialize)numericHapi).BeginInit();
            SuspendLayout();
            // 
            // labelFTI
            // 
            labelFTI.AutoSize = true;
            labelFTI.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFTI.ForeColor = Color.Black;
            labelFTI.Location = new Point(304, 217);
            labelFTI.Name = "labelFTI";
            labelFTI.Size = new Size(80, 54);
            labelFTI.TabIndex = 0;
            labelFTI.Text = "FTI";
            // 
            // buttonX
            // 
            buttonX.Location = new Point(126, 30);
            buttonX.Name = "buttonX";
            buttonX.Size = new Size(94, 29);
            buttonX.TabIndex = 1;
            buttonX.Text = "Leviz X";
            buttonX.UseVisualStyleBackColor = true;
            buttonX.Click += buttonX_Click;
            // 
            // buttonY
            // 
            buttonY.Location = new Point(268, 30);
            buttonY.Name = "buttonY";
            buttonY.Size = new Size(94, 29);
            buttonY.TabIndex = 2;
            buttonY.Text = "Leviz Y";
            buttonY.UseVisualStyleBackColor = true;
            buttonY.Click += buttonY_Click;
            // 
            // buttonRivendos
            // 
            buttonRivendos.Location = new Point(427, 30);
            buttonRivendos.Name = "buttonRivendos";
            buttonRivendos.Size = new Size(94, 29);
            buttonRivendos.TabIndex = 3;
            buttonRivendos.Text = "Rivendos";
            buttonRivendos.UseVisualStyleBackColor = true;
            buttonRivendos.Click += buttonRivendos_Click;
            // 
            // labelHapi
            // 
            labelHapi.AutoSize = true;
            labelHapi.Location = new Point(60, 88);
            labelHapi.Name = "labelHapi";
            labelHapi.Size = new Size(44, 20);
            labelHapi.TabIndex = 4;
            labelHapi.Text = "Hapi:";
            // 
            // numericHapi
            // 
            numericHapi.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numericHapi.Location = new Point(126, 86);
            numericHapi.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numericHapi.Name = "numericHapi";
            numericHapi.Size = new Size(150, 27);
            numericHapi.TabIndex = 5;
            numericHapi.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // labelStatusi
            // 
            labelStatusi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelStatusi.AutoSize = true;
            labelStatusi.Font = new Font("Segoe UI", 10F);
            labelStatusi.Location = new Point(24, 407);
            labelStatusi.Name = "labelStatusi";
            labelStatusi.Size = new Size(74, 23);
            labelStatusi.TabIndex = 6;
            labelStatusi.Text = "X: 0, Y: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(682, 450);
            Controls.Add(labelStatusi);
            Controls.Add(numericHapi);
            Controls.Add(labelHapi);
            Controls.Add(buttonRivendos);
            Controls.Add(buttonY);
            Controls.Add(buttonX);
            Controls.Add(labelFTI);
            MinimumSize = new Size(450, 300);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Levizja e Label - C#";
            ((System.ComponentModel.ISupportInitialize)numericHapi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFTI;
        private Button buttonX;
        private Button buttonY;
        private Button buttonRivendos;
        private Label labelHapi;
        private NumericUpDown numericHapi;
        private Label labelStatusi;
    }
}
