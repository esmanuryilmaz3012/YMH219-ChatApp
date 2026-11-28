using System.Net.Sockets;
using System.IO;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private TcpClient? client;
        private StreamWriter? writer;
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
                // Bağlantının üzerinden bir yazıcı oluştur
                writer = new StreamWriter(client.GetStream()) { AutoFlush = true };

                // Kullanıcı adını ilk satır olarak gönder
                await writer.WriteLineAsync(txtUsername.Text.Trim());

                // Bağlandıktan sonra ad değiştirilmesin
                txtUsername.Enabled = false;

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
