using System.Net;
using System.Net.Sockets;
using System.IO;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener? listener;
        private CancellationTokenSource? cts;
        private readonly List<ConnectedClient> bagliIstemciler = new();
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
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            listener?.Stop();

            foreach (var istemci in bagliIstemciler.ToArray())
                istemci.Tcp.Close();
            bagliIstemciler.Clear();
            GuncelleBagliIstemciListesi();

            ResetUi();
        }
        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    TcpClient tcp = await listener!.AcceptTcpClientAsync(token);
                    var istemci = new ConnectedClient(tcp);
                    bagliIstemciler.Add(istemci);
                    _ = HandleClientAsync(istemci);
                }
                catch (OperationCanceledException) { break; }
                catch (ObjectDisposedException) { break; }
                catch (SocketException) { break; }
            }
        }
        private class ConnectedClient
        {
            public TcpClient Tcp { get; }
            public StreamReader Reader { get; }
            public StreamWriter Writer { get; }
            public string Name { get; set; } = "";

            public ConnectedClient(TcpClient tcp)
            {
                Tcp = tcp;
                var stream = tcp.GetStream();
                Reader = new StreamReader(stream);
                Writer = new StreamWriter(stream) { AutoFlush = true };
            }
        }
        private async Task HandleClientAsync(ConnectedClient istemci)
        {
            string adres = istemci.Tcp.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";

            try
            {
                // İlk satır kullanıcı adı
                string? ad = await istemci.Reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(ad))
                    return;

                istemci.Name = ad.Trim();
                GuncelleBagliIstemciListesi();
                lstClients.Items.Add($"{DateTime.Now:HH:mm:ss} - {istemci.Name} ({adres}) bağlandı");

                // Sonraki satırlar mesaj
                string? satir;
                while ((satir = await istemci.Reader.ReadLineAsync()) != null)
                {
                    string yayin = $"{DateTime.Now:HH:mm:ss} - {istemci.Name}: {satir}";
                    lstClients.Items.Add(yayin);
                    await YayinlaAsync(yayin, istemci);
                }
            }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            finally
            {
                bagliIstemciler.Remove(istemci);
                GuncelleBagliIstemciListesi();

                if (istemci.Name != "")
                    lstClients.Items.Add($"{DateTime.Now:HH:mm:ss} - {istemci.Name} ayrıldı");
                istemci.Tcp.Close();
            }
        }
        private async Task YayinlaAsync(string mesaj, ConnectedClient gonderen)
        {
            foreach (var diger in bagliIstemciler.ToArray())
            {
                if (diger == gonderen || diger.Name == "")
                    continue;

                try
                {
                    await diger.Writer.WriteLineAsync(mesaj);
                }
                catch (IOException) { }
                catch (ObjectDisposedException) { }
            }
        }
        private void GuncelleBagliIstemciListesi()
        {
            lstBagliIstemciler.Items.Clear();
            foreach (var istemci in bagliIstemciler)
            {
                if (istemci.Name == "")
                    continue;

                string adres = istemci.Tcp.Client.RemoteEndPoint?.ToString() ?? "-";
                lstBagliIstemciler.Items.Add($"{istemci.Name} - {adres}");
            }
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
