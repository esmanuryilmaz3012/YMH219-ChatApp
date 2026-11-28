namespace ChatServer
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
            Label = new Label();
            btnBaslat = new Button();
            btnDurdur = new Button();
            txtPort = new TextBox();
            lstClients = new ListBox();
            lblStatus = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            lstBagliIstemciler = new ListBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            Label.Location = new Point(12, 30);
            Label.Name = "Label";
            Label.Size = new Size(40, 18);
            Label.TabIndex = 0;
            Label.Text = "Port";
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(174, 30);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(75, 23);
            btnBaslat.TabIndex = 1;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.Enabled = false;
            btnDurdur.Location = new Point(267, 30);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(75, 23);
            btnDurdur.TabIndex = 2;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(58, 30);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 0;
            txtPort.Text = "5000";
            txtPort.TextChanged += txtPort_TextChanged;
            // 
            // lstClients
            // 
            lstClients.Dock = DockStyle.Fill;
            lstClients.FormattingEnabled = true;
            lstClients.Location = new Point(0, 80);
            lstClients.Name = "lstClients";
            lstClients.Size = new Size(800, 317);
            lstClients.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStatus.Location = new Point(12, 16);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(126, 19);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Durum: Kapalı";
            lblStatus.Click += lblStatus_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(Label);
            panel1.Controls.Add(txtPort);
            panel1.Controls.Add(btnBaslat);
            panel1.Controls.Add(btnDurdur);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 80);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblStatus);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 397);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 53);
            panel2.TabIndex = 7;
            // 
            // lstBagliIstemciler
            // 
            lstBagliIstemciler.Dock = DockStyle.Right;
            lstBagliIstemciler.FormattingEnabled = true;
            lstBagliIstemciler.Location = new Point(680, 80);
            lstBagliIstemciler.Name = "lstBagliIstemciler";
            lstBagliIstemciler.Size = new Size(120, 317);
            lstBagliIstemciler.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstBagliIstemciler);
            Controls.Add(lstClients);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "ChatServer - Sunucu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label Label;
        private Button btnBaslat;
        private Button btnDurdur;
        private TextBox txtPort;
        private ListBox lstClients;
        private Label lblStatus;
        private Panel panel1;
        private Panel panel2;
        private ListBox lstBagliIstemciler;
    }
}
