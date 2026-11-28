using System.Net;
using System.Net.Sockets;
using System.IO;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener? listener;
        private CancellationTokenSource? cts;
        private readonly List<TcpClient> bagliIstemciler = new();
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnBaslat_Click(object sender, EventArgs e)
        {
            // 1. Port kontrolü
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port numarası girin (1-65535).", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Dinleyiciyi oluştur ve başlat
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                cts = new CancellationTokenSource();

                // 3. Arayüzü "çalışıyor" durumuna getir
                btnBaslat.Enabled = false;
                btnDurdur.Enabled = true;
                txtPort.Enabled = false;
                lblStatus.Text = $"Durum: Çalışıyor (port {port})";

                // 4. İstemci bağlantılarını kabul etmeye başla
                await AcceptClientsAsync(cts.Token);
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı: {ex.Message}", "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetUi();
            }
        }
        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    TcpClient client = await listener!.AcceptTcpClientAsync(token);
                    bagliIstemciler.Add(client);

                    // İstemciyi arka planda işle, döngü yeni bağlantıları kabul etmeye devam etsin
                    _ = HandleClientAsync(client, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    break;
                }
            }
        }
        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            string adres = client.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";

            try
            {
                var reader = new StreamReader(client.GetStream());

                // İlk satır kullanıcı adı
                string? kullaniciAdi = await reader.ReadLineAsync(token);

                if (!string.IsNullOrWhiteSpace(kullaniciAdi))
                {
                    lstClients.Items.Add($"{DateTime.Now:HH:mm:ss} - {kullaniciAdi} ({adres})");
                }
            }
            catch (IOException)
            {
                // İstemci aniden bağlantıyı kapattı
            }
            catch (OperationCanceledException)
            {
                // Sunucu durduruldu
            }
        }
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            cts?.Cancel();      // Döngüye "dur" sinyali gönder
            listener?.Stop();   // Dinleyiciyi kapat, bekleyen AcceptTcpClientAsync'i kır
            ResetUi();
        }

        private void ResetUi()
        {
            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
            txtPort.Enabled = true;
            lblStatus.Text = "Durum: Kapalı";
        }

        private void txtPort_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
