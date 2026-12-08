namespace Cervo
{
    partial class FrmFirma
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
            label2 = new Label();
            BtnChiudi = new Button();
            BtnFirmaSmartCard = new Button();
            TbcFirme = new TabControl();
            tbpFirmaP7m = new TabPage();
            BtnFirmaClassiNet = new Button();
            BtnFirma = new Button();
            label3 = new Label();
            TxtPercorsoNomeFile = new TextBox();
            BtnTrovaFileDaFirmare = new Button();
            CmbCertificati = new ComboBox();
            label1 = new Label();
            TbpFirmaXML = new TabPage();
            CmbCertificatiFirmaXML = new ComboBox();
            label5 = new Label();
            BtnFirmaXML2 = new Button();
            BtnFirmaXML = new Button();
            label4 = new Label();
            TxtPercorsoNomeFileXML = new TextBox();
            BtnTrovaFileXML = new Button();
            TbcFirme.SuspendLayout();
            tbpFirmaP7m.SuspendLayout();
            TbpFirmaXML.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.BackColor = Color.Turquoise;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(801, 22);
            label2.TabIndex = 8;
            label2.Text = "Cervo - Firma dei file";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // BtnChiudi
            // 
            BtnChiudi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnChiudi.Image = Properties.Resources.Chiudi_uxwing;
            BtnChiudi.ImageAlign = ContentAlignment.MiddleLeft;
            BtnChiudi.Location = new Point(685, 308);
            BtnChiudi.Name = "BtnChiudi";
            BtnChiudi.Size = new Size(75, 23);
            BtnChiudi.TabIndex = 9;
            BtnChiudi.Text = "Chiudi";
            BtnChiudi.TextAlign = ContentAlignment.MiddleRight;
            BtnChiudi.UseVisualStyleBackColor = true;
            BtnChiudi.Click += BtnChiudi_Click;
            // 
            // BtnFirmaSmartCard
            // 
            BtnFirmaSmartCard.Location = new Point(4, 300);
            BtnFirmaSmartCard.Name = "BtnFirmaSmartCard";
            BtnFirmaSmartCard.Size = new Size(199, 23);
            BtnFirmaSmartCard.TabIndex = 24;
            BtnFirmaSmartCard.Text = "Firma Smart Card";
            BtnFirmaSmartCard.UseVisualStyleBackColor = true;
            BtnFirmaSmartCard.Click += BtnFirmaSmartCard_Click;
            // 
            // TbcFirme
            // 
            TbcFirme.Controls.Add(tbpFirmaP7m);
            TbcFirme.Controls.Add(TbpFirmaXML);
            TbcFirme.Dock = DockStyle.Top;
            TbcFirme.Location = new Point(0, 22);
            TbcFirme.Name = "TbcFirme";
            TbcFirme.SelectedIndex = 0;
            TbcFirme.Size = new Size(801, 262);
            TbcFirme.TabIndex = 25;
            // 
            // tbpFirmaP7m
            // 
            tbpFirmaP7m.Controls.Add(BtnFirmaClassiNet);
            tbpFirmaP7m.Controls.Add(BtnFirma);
            tbpFirmaP7m.Controls.Add(label3);
            tbpFirmaP7m.Controls.Add(TxtPercorsoNomeFile);
            tbpFirmaP7m.Controls.Add(BtnTrovaFileDaFirmare);
            tbpFirmaP7m.Controls.Add(CmbCertificati);
            tbpFirmaP7m.Controls.Add(label1);
            tbpFirmaP7m.Location = new Point(4, 24);
            tbpFirmaP7m.Name = "tbpFirmaP7m";
            tbpFirmaP7m.Padding = new Padding(3);
            tbpFirmaP7m.Size = new Size(793, 234);
            tbpFirmaP7m.TabIndex = 0;
            tbpFirmaP7m.Text = "Firma formato p7m";
            tbpFirmaP7m.UseVisualStyleBackColor = true;
            // 
            // BtnFirmaClassiNet
            // 
            BtnFirmaClassiNet.Location = new Point(124, 98);
            BtnFirmaClassiNet.Name = "BtnFirmaClassiNet";
            BtnFirmaClassiNet.Size = new Size(75, 23);
            BtnFirmaClassiNet.TabIndex = 23;
            BtnFirmaClassiNet.Text = "Firma";
            BtnFirmaClassiNet.UseVisualStyleBackColor = true;
            BtnFirmaClassiNet.Click += BtnFirmaClassiNet_Click;
            // 
            // BtnFirma
            // 
            BtnFirma.Location = new Point(8, 98);
            BtnFirma.Name = "BtnFirma";
            BtnFirma.Size = new Size(75, 23);
            BtnFirma.TabIndex = 22;
            BtnFirma.Text = "Firma";
            BtnFirma.UseVisualStyleBackColor = true;
            BtnFirma.Click += BtnFirma_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 51);
            label3.Name = "label3";
            label3.Size = new Size(172, 15);
            label3.TabIndex = 21;
            label3.Text = "Percorso e nome file da firmare";
            // 
            // TxtPercorsoNomeFile
            // 
            TxtPercorsoNomeFile.Location = new Point(6, 69);
            TxtPercorsoNomeFile.Name = "TxtPercorsoNomeFile";
            TxtPercorsoNomeFile.ReadOnly = true;
            TxtPercorsoNomeFile.Size = new Size(311, 23);
            TxtPercorsoNomeFile.TabIndex = 20;
            // 
            // BtnTrovaFileDaFirmare
            // 
            BtnTrovaFileDaFirmare.Location = new Point(323, 69);
            BtnTrovaFileDaFirmare.Name = "BtnTrovaFileDaFirmare";
            BtnTrovaFileDaFirmare.Size = new Size(31, 23);
            BtnTrovaFileDaFirmare.TabIndex = 19;
            BtnTrovaFileDaFirmare.Text = "...";
            BtnTrovaFileDaFirmare.UseVisualStyleBackColor = true;
            BtnTrovaFileDaFirmare.Click += BtnTrovaFileDaFirmare_Click;
            // 
            // CmbCertificati
            // 
            CmbCertificati.FormattingEnabled = true;
            CmbCertificati.Location = new Point(6, 20);
            CmbCertificati.Name = "CmbCertificati";
            CmbCertificati.Size = new Size(370, 23);
            CmbCertificati.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 2);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 2;
            label1.Text = "Certificati:";
            // 
            // TbpFirmaXML
            // 
            TbpFirmaXML.Controls.Add(CmbCertificatiFirmaXML);
            TbpFirmaXML.Controls.Add(label5);
            TbpFirmaXML.Controls.Add(BtnFirmaXML2);
            TbpFirmaXML.Controls.Add(BtnFirmaXML);
            TbpFirmaXML.Controls.Add(label4);
            TbpFirmaXML.Controls.Add(TxtPercorsoNomeFileXML);
            TbpFirmaXML.Controls.Add(BtnTrovaFileXML);
            TbpFirmaXML.Location = new Point(4, 24);
            TbpFirmaXML.Name = "TbpFirmaXML";
            TbpFirmaXML.Padding = new Padding(3);
            TbpFirmaXML.Size = new Size(793, 234);
            TbpFirmaXML.TabIndex = 1;
            TbpFirmaXML.Text = "Firma XML";
            TbpFirmaXML.UseVisualStyleBackColor = true;
            // 
            // CmbCertificatiFirmaXML
            // 
            CmbCertificatiFirmaXML.FormattingEnabled = true;
            CmbCertificatiFirmaXML.Location = new Point(8, 21);
            CmbCertificatiFirmaXML.Name = "CmbCertificatiFirmaXML";
            CmbCertificatiFirmaXML.Size = new Size(370, 23);
            CmbCertificatiFirmaXML.TabIndex = 30;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 3);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 29;
            label5.Text = "Certificati:";
            // 
            // BtnFirmaXML2
            // 
            BtnFirmaXML2.Location = new Point(125, 110);
            BtnFirmaXML2.Name = "BtnFirmaXML2";
            BtnFirmaXML2.Size = new Size(85, 23);
            BtnFirmaXML2.TabIndex = 28;
            BtnFirmaXML2.Text = "Firma XML 2";
            BtnFirmaXML2.UseVisualStyleBackColor = true;
            BtnFirmaXML2.Click += BtnFirmaXML2_Click;
            // 
            // BtnFirmaXML
            // 
            BtnFirmaXML.Location = new Point(11, 110);
            BtnFirmaXML.Name = "BtnFirmaXML";
            BtnFirmaXML.Size = new Size(99, 23);
            BtnFirmaXML.TabIndex = 27;
            BtnFirmaXML.Text = "Firma XML";
            BtnFirmaXML.UseVisualStyleBackColor = true;
            BtnFirmaXML.Click += BtnFirmaXML_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 52);
            label4.Name = "label4";
            label4.Size = new Size(199, 15);
            label4.TabIndex = 26;
            label4.Text = "Percorso e nome file da firmare XML";
            // 
            // TxtPercorsoNomeFileXML
            // 
            TxtPercorsoNomeFileXML.Location = new Point(6, 70);
            TxtPercorsoNomeFileXML.Name = "TxtPercorsoNomeFileXML";
            TxtPercorsoNomeFileXML.ReadOnly = true;
            TxtPercorsoNomeFileXML.Size = new Size(311, 23);
            TxtPercorsoNomeFileXML.TabIndex = 25;
            // 
            // BtnTrovaFileXML
            // 
            BtnTrovaFileXML.Location = new Point(323, 70);
            BtnTrovaFileXML.Name = "BtnTrovaFileXML";
            BtnTrovaFileXML.Size = new Size(31, 23);
            BtnTrovaFileXML.TabIndex = 24;
            BtnTrovaFileXML.Text = "...";
            BtnTrovaFileXML.UseVisualStyleBackColor = true;
            BtnTrovaFileXML.Click += BtnTrovaFileXML_Click;
            // 
            // FrmFirma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 380);
            Controls.Add(TbcFirme);
            Controls.Add(BtnFirmaSmartCard);
            Controls.Add(BtnChiudi);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmFirma";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmFirma";
            Load += FrmFirma_Load;
            TbcFirme.ResumeLayout(false);
            tbpFirmaP7m.ResumeLayout(false);
            tbpFirmaP7m.PerformLayout();
            TbpFirmaXML.ResumeLayout(false);
            TbpFirmaXML.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private Button BtnChiudi;
        private Button BtnFirmaSmartCard;
        private TabControl TbcFirme;
        private TabPage tbpFirmaP7m;
        private TabPage TbpFirmaXML;
        private Button BtnFirmaClassiNet;
        private Button BtnFirma;
        private Label label3;
        private TextBox TxtPercorsoNomeFile;
        private Button BtnTrovaFileDaFirmare;
        private ComboBox CmbCertificati;
        private Label label1;
        private Button BtnFirmaXML2;
        private Button BtnFirmaXML;
        private Label label4;
        private TextBox TxtPercorsoNomeFileXML;
        private Button BtnTrovaFileXML;
        private ComboBox CmbCertificatiFirmaXML;
        private Label label5;
    }
}