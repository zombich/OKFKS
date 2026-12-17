using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace LabWork14
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void StartServer_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(ListenPortBox.Text, out int port))
            {
                MessageBox.Show("Укажите корректный порт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _cts?.Cancel();
            _listener?.Stop();

            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Loopback, port);
            _listener.Start();
            StartServerButton.IsEnabled = false;

            await ListenLoopAsync(_listener, _cts.Token);
        }

        private async Task ListenLoopAsync(TcpListener listener, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                using TcpClient client = await listener.AcceptTcpClientAsync(ct);
                using NetworkStream stream = client.GetStream();
                using var reader = new StreamReader(stream, Encoding.UTF8);
                string? payload = await reader.ReadToEndAsync(ct);

                if (!string.IsNullOrWhiteSpace(payload))
                {
                    Dispatcher.Invoke(() => GetData(payload));
                }
            }
        }

        private void GetData(string base64Packet)
        {
            try
            {
                byte[] fullData = Convert.FromBase64String(base64Packet);
                byte[] iv = fullData[..16];
                byte[] cipherBytes = fullData[16..];

                string plainText = DecryptData(cipherBytes, DeriveKey(KeyTextBox.Text), iv);
                AddMessage(plainText);
            }
            catch (Exception ex)
            {
                AddMessage($"Неверный ключ: {ex.Message}");
            }
        }

        private async void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            string message = $"{UsernameTextBox.Text} : {MessageBoxInput.Text}";
            if (string.IsNullOrEmpty(message))
                return;

            if (!int.TryParse(TargetPortBox.Text, out int targetPort))
            {
                MessageBox.Show("Укажите корректный порт собеседника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                byte[] key = DeriveKey(KeyTextBox.Text);
                byte[] iv = RandomNumberGenerator.GetBytes(16);
                byte[] cipherBytes = EncryptData(message, key, iv);

                byte[] packet = new byte[iv.Length + cipherBytes.Length];
                Buffer.BlockCopy(iv, 0, packet, 0, iv.Length);
                Buffer.BlockCopy(cipherBytes, 0, packet, iv.Length, cipherBytes.Length);
                string base64Packet = Convert.ToBase64String(packet);

                using var client = new TcpClient();
                await client.ConnectAsync(IPAddress.Loopback, targetPort);
                using var writer = new StreamWriter(client.GetStream(), Encoding.UTF8);
                await writer.WriteAsync(base64Packet);
                await writer.FlushAsync();

                AddMessage(message);
            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }

        private static byte[] DeriveKey(string secret) => SHA256.HashData(Encoding.UTF8.GetBytes(secret));

        private static byte[] EncryptData(string text, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs, Encoding.UTF8))
                sw.Write(text);

            return ms.ToArray();
        }

        private static string DecryptData(byte[] cipherBytes, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream(cipherBytes);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var sr = new StreamReader(cs, Encoding.UTF8);
            return sr.ReadToEnd();
        }

        private void AddMessage(string line)
        {
            ChatTextBox.AppendText($"[{DateTime.Now}] {line}\n");
        }

        protected override void OnClosed(EventArgs e)
        {
            _listener?.Stop();
            base.OnClosed(e);
        }
    }
}