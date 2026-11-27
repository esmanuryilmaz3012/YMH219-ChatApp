using System.Net.Sockets;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private TcpClient? client;
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı boşsa bağlanma
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Port kontrolü
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Geçerli bir port girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                client = new TcpClient();
                await client.ConnectAsync(txtIp.Text, port);

                lblStatus.Text = $"Durum: Bağlı ({txtIp.Text}:{port})";
                btnBaglan.Enabled = false;
                btnBaglantiKes.Enabled = true;
                txtMesaj.Enabled = true;
                btnGonder.Enabled = true;
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Bağlantı kurulamadı: {ex.Message}", "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                client?.Dispose();
                client = null;
            }

        }
    }
}
