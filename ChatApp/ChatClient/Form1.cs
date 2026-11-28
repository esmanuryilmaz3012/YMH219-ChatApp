using System.Net.Sockets;
using System.IO;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private TcpClient? client;
        private StreamWriter? writer;
        private StreamReader? reader;
        public Form1()
        {
            InitializeComponent();
            AcceptButton = btnGonder;
        }

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(kullaniciAdi))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin (1-65535).", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                client = new TcpClient();
                await client.ConnectAsync(txtIp.Text.Trim(), port);

                var stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                // İlk satır olarak kullanıcı adını gönder
                await writer.WriteLineAsync(kullaniciAdi);

                txtUsername.Enabled = false;
                txtIp.Enabled = false;
                txtPort.Enabled = false;
                btnBaglan.Enabled = false;
                btnBaglantiKes.Enabled = true;
                txtMesajlar.Enabled = true;
                btnGonder.Enabled = true;
                lblStatus.Text = $"Durum: Bağlı ({txtIp.Text}:{port})";
                lstMesajlar.Items.Add($"{DateTime.Now:HH:mm:ss} - Sunucuya bağlandınız.");

                // Sunucudan gelen mesajları arka planda dinle
                _ = DinleAsync();
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Bağlantı kurulamadı: {ex.Message}", "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                BaglantiKapat();
            }
            catch (IOException)
            {
                MessageBox.Show("Sunucuyla iletişim kurulamadı.", "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                BaglantiKapat();
            }
        }

        private async Task DinleAsync()
        {
            var okuyucu = reader;
            if (okuyucu == null)
                return;

            try
            {
                string? satir;
                while ((satir = await okuyucu.ReadLineAsync()) != null)
                {
                    lstMesajlar.Items.Add(satir);
                }
                lstMesajlar.Items.Add($"{DateTime.Now:HH:mm:ss} - Sunucu bağlantıyı kapattı.");
            }
            catch (IOException)
            {
                lstMesajlar.Items.Add($"{DateTime.Now:HH:mm:ss} - Bağlantı koptu.");
            }
            catch (ObjectDisposedException)
            {
                // Bağlantı kullanıcı tarafından kesildi, sessizce çık
            }
            finally
            {
                BaglantiKapat();
            }
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string mesaj = txtMesajlar.Text.Trim();
            if (string.IsNullOrEmpty(mesaj) || writer == null)
                return;

            try
            {
                await writer.WriteLineAsync(mesaj);
                lstMesajlar.Items.Add($"{DateTime.Now:HH:mm:ss} - Ben: {mesaj}");
                txtMesajlar.Clear();
                txtMesajlar.Focus();
            }
            catch (IOException)
            {
                MessageBox.Show("Mesaj gönderilemedi, bağlantı kopmuş olabilir.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                BaglantiKapat();
            }
            catch (ObjectDisposedException) { }
        }

        private void btnBaglantiKes_Click(object sender, EventArgs e)
        {
            BaglantiKapat();
            lstMesajlar.Items.Add($"{DateTime.Now:HH:mm:ss} - Bağlantı kesildi.");
        }

        private void BaglantiKapat()
        {
            writer?.Dispose();
            reader?.Dispose();
            client?.Close();
            writer = null;
            reader = null;
            client = null;

            txtUsername.Enabled = true;
            txtIp.Enabled = true;
            txtPort.Enabled = true;
            btnBaglan.Enabled = true;
            btnBaglantiKes.Enabled = false;
            txtMesajlar.Enabled = false;
            btnGonder.Enabled = false;
            lblStatus.Text = "Durum: Bağlı Değil";
        }
    }
}
