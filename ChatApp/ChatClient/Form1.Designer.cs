namespace ChatClient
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
            btnBaglan = new Button();
            btnBaglantiKes = new Button();
            lblUsername = new Label();
            lblIp = new Label();
            lblPort = new Label();
            panel1 = new Panel();
            lblStatus = new Label();
            btnGonder = new Button();
            txtMesajlar = new TextBox();
            panel2 = new Panel();
            txtIp = new TextBox();
            txtUsername = new TextBox();
            txtPort = new TextBox();
            lstMesajlar = new ListBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(589, 33);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(75, 23);
            btnBaglan.TabIndex = 0;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;
            // 
            // btnBaglantiKes
            // 
            btnBaglantiKes.Enabled = false;
            btnBaglantiKes.FlatStyle = FlatStyle.Popup;
            btnBaglantiKes.Location = new Point(684, 33);
            btnBaglantiKes.Name = "btnBaglantiKes";
            btnBaglantiKes.Size = new Size(104, 23);
            btnBaglantiKes.TabIndex = 1;
            btnBaglantiKes.Text = "Bağlantıyı Kes";
            btnBaglantiKes.UseVisualStyleBackColor = true;
            btnBaglantiKes.Click += btnBaglantiKes_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(12, 40);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(73, 15);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // lblIp
            // 
            lblIp.AutoSize = true;
            lblIp.Location = new Point(239, 40);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(60, 15);
            lblIp.TabIndex = 3;
            lblIp.Text = "Sunucu IP";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(433, 40);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(29, 15);
            lblPort.TabIndex = 4;
            lblPort.Text = "Port";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(btnGonder);
            panel1.Controls.Add(txtMesajlar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 389);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 61);
            panel1.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 26);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(106, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Durum: Bağlı Değil";
            // 
            // btnGonder
            // 
            btnGonder.Anchor = AnchorStyles.Right;
            btnGonder.Enabled = false;
            btnGonder.Location = new Point(674, 23);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(105, 23);
            btnGonder.TabIndex = 7;
            btnGonder.Text = "Mesaj Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // txtMesajlar
            // 
            txtMesajlar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMesajlar.Enabled = false;
            txtMesajlar.Location = new Point(169, 23);
            txtMesajlar.Name = "txtMesajlar";
            txtMesajlar.Size = new Size(484, 23);
            txtMesajlar.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtIp);
            panel2.Controls.Add(txtUsername);
            panel2.Controls.Add(txtPort);
            panel2.Controls.Add(lblUsername);
            panel2.Controls.Add(btnBaglantiKes);
            panel2.Controls.Add(lblIp);
            panel2.Controls.Add(btnBaglan);
            panel2.Controls.Add(lblPort);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 87);
            panel2.TabIndex = 6;
            // 
            // txtIp
            // 
            txtIp.Location = new Point(305, 32);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(100, 23);
            txtIp.TabIndex = 8;
            txtIp.Text = "127.0.0.1";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(91, 33);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(127, 23);
            txtUsername.TabIndex = 8;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(468, 34);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 7;
            txtPort.Text = "5000";
            // 
            // lstMesajlar
            // 
            lstMesajlar.Dock = DockStyle.Fill;
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(0, 87);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(800, 302);
            lstMesajlar.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstMesajlar);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "ChatApp - Client";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel1;
        private Label lblPort;
        private Panel panel2;
        private TextBox txtPort;
        private Button btnBaglan;
        private Button btnBaglantiKes;
        private TextBox textBox2;
        private ListBox txtMesaj;
        private Label lblStatus;
        private Button btnGonder;
        private TextBox txtMesajlar;
        private ListBox lstMesajlar;
        private TextBox txtUsername;
        private TextBox txtIp;
        private Label lblUsername;
        private Label lblIp;
    }
}
