using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace Task2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RSA _myRsa = RSA.Create(2048);
        private byte[]? _publicKey;
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void StartServer_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(ListenPortTextBox.Text, out int port))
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

        private async Task ListenLoopAsync(TcpListener listener, CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    using TcpClient client = await listener.AcceptTcpClientAsync(cancellationToken);
                    using NetworkStream stream = client.GetStream();
                    using var reader = new StreamReader(stream, Encoding.UTF8);
                    using var writer = new StreamWriter(stream, Encoding.UTF8);

                    string? line = await reader.ReadLineAsync(cancellationToken);
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (line == "GET_PUBLIC_KEY")
                    {
                        string pubBase64 = Convert.ToBase64String(_myRsa.ExportRSAPublicKey());
                        await writer.WriteLineAsync(pubBase64);
                        await writer.FlushAsync(cancellationToken);
                        continue;
                    }

                    Dispatcher.Invoke(() => ProcessPacket(line));
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() => AddMessage($"[Ошибка сети] {ex.Message}"));
            }
        }

        private async void GetKeyButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TargetPortTextBox.Text, out int targetPort)) return;

            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(IPAddress.Loopback, targetPort);
                using NetworkStream stream = client.GetStream();
                using var writer = new StreamWriter(stream, Encoding.UTF8);
                using var reader = new StreamReader(stream, Encoding.UTF8);

                await writer.WriteLineAsync("GET_PUBLIC_KEY");
                await writer.FlushAsync();

                string? key = await reader.ReadLineAsync();
                if (!string.IsNullOrWhiteSpace(key))
                    _publicKey = Convert.FromBase64String(key);
            }
            catch (Exception ex)
            {
                AddMessage($"Не удалось получить открытый ключ");
            }
        }

        private void ProcessPacket(string data)
        {
            try
            {
                string[] parts = data.Split('|');
                if (parts.Length != 4 || parts[0] != "MSG") 
                    return;

                byte[] encryptedAesKey = Convert.FromBase64String(parts[1]);
                byte[] iv = Convert.FromBase64String(parts[2]);
                byte[] cipherBytes = Convert.FromBase64String(parts[3]);

                byte[] aesKey = _myRsa.Decrypt(encryptedAesKey, RSAEncryptionPadding.OaepSHA256);

                string text = DecryptData(cipherBytes, aesKey, iv);
                AddMessage(text);
            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }

        private async void SendMessageButton_Click(object sender, RoutedEventArgs e)
        {
            string message = $"{UsernameTextBox.Text} : {MessageTextBox.Text}";
            if (string.IsNullOrEmpty(message)) return;

            if (_publicKey == null)
            {
                MessageBox.Show("Нет ключа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TargetPortTextBox.Text, out int targetPort)) 
                return;

            try
            {
                byte[] aesKey = RandomNumberGenerator.GetBytes(32);
                byte[] iv = RandomNumberGenerator.GetBytes(16);

                byte[] cipherBytes = EncryptData(message, aesKey, iv);

                byte[] encryptedAesKey;
                using (var peerRsa = RSA.Create())
                {
                    peerRsa.ImportRSAPublicKey(_publicKey, out _);
                    encryptedAesKey = peerRsa.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);
                }

                string packet = string.Join('|',
                    "MSG",
                    Convert.ToBase64String(encryptedAesKey),
                    Convert.ToBase64String(iv),
                    Convert.ToBase64String(cipherBytes));

                using var client = new TcpClient();
                await client.ConnectAsync(IPAddress.Loopback, targetPort);
                using var writer = new StreamWriter(client.GetStream(), Encoding.UTF8);
                await writer.WriteLineAsync(packet);
                await writer.FlushAsync();

                AddMessage(message);
                MessageTextBox.Clear();
            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }

        private static byte[] EncryptData(string plainText, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs, Encoding.UTF8))
                sw.Write(plainText);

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
            _cts?.Cancel();
            _listener?.Stop();
            base.OnClosed(e);
        }
    }
}
