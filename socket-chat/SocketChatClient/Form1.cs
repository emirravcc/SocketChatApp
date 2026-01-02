using SocketChatCommon;

namespace SocketChatClient;

public partial class Form1 : Form
{
    private ChatClient _chatClient;
    private bool _isConnecting = false;

    public Form1()
    {
        InitializeComponent();
        InitializeChatClient();
        UpdateConnectionStatus(false);
    }

    /// <summary>
    /// ChatClient'ı başlatır ve event handler'ları bağlar
    /// </summary>
    private void InitializeChatClient()
    {
        _chatClient = new ChatClient();
        
        // Event handler'ları bağla
        _chatClient.ConnectionStatusChanged += OnConnectionStatusChanged;
        _chatClient.MessageReceived += OnMessageReceived;
        _chatClient.ErrorOccurred += OnErrorOccurred;
        _chatClient.UserListUpdated += OnUserListUpdated;
    }

    /// <summary>
    /// Bağlantı durumu değiştiğinde çağrılır
    /// </summary>
    private void OnConnectionStatusChanged(bool isConnected)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<bool>(OnConnectionStatusChanged), isConnected);
            return;
        }

        UpdateConnectionStatus(isConnected);
        _isConnecting = false;
    }

    /// <summary>
    /// Yeni mesaj alındığında çağrılır
    /// </summary>
    private void OnMessageReceived(SocketChatCommon.Message message)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnMessageReceived(message));
            return;
        }

        DisplayMessage(message);
    }

    /// <summary>
    /// Hata oluştuğunda çağrılır
    /// </summary>
    private void OnErrorOccurred(string errorMessage)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<string>(OnErrorOccurred), errorMessage);
            return;
        }

        MessageBox.Show(errorMessage, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        _isConnecting = false;
        UpdateConnectionStatus(false);
    }

    /// <summary>
    /// Kullanıcı listesi güncellendiğinde çağrılır
    /// </summary>
    private void OnUserListUpdated(List<string> userList)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<List<string>>(OnUserListUpdated), userList);
            return;
        }

        UpdateUserList(userList);
    }

    /// <summary>
    /// Bağlantı durumunu günceller
    /// </summary>
    private void UpdateConnectionStatus(bool isConnected)
    {
        if (isConnected)
        {
            lblConnectionStatus.Text = "Bağlandı";
            lblConnectionStatus.ForeColor = Color.Green;
            btnConnect.Text = "Bağlantıyı Kes";
            
            // Bağlantı kontrollerini devre dışı bırak
            txtServerIP.Enabled = false;
            txtPort.Enabled = false;
            txtUsername.Enabled = false;
            
            // Mesaj kontrollerini etkinleştir
            txtMessage.Enabled = true;
            btnSend.Enabled = true;
            txtMessage.Focus();
        }
        else
        {
            lblConnectionStatus.Text = "Bağlantı Kesildi";
            lblConnectionStatus.ForeColor = Color.Red;
            btnConnect.Text = "Bağlan";
            
            // Bağlantı kontrollerini etkinleştir
            txtServerIP.Enabled = true;
            txtPort.Enabled = true;
            txtUsername.Enabled = true;
            
            // Mesaj kontrollerini devre dışı bırak
            txtMessage.Enabled = false;
            btnSend.Enabled = false;
            txtMessage.Clear();
            
            // Kullanıcı listesini temizle
            lstOnlineUsers.Items.Clear();
        }
        
        btnConnect.Enabled = !_isConnecting;
    }

    /// <summary>
    /// Mesajı sohbet ekranında gösterir
    /// </summary>
    private void DisplayMessage(SocketChatCommon.Message message)
    {
        string displayText = message.GetDisplayText();
        
        // Mesaj türüne göre renklendirme
        Color messageColor = message.Type switch
        {
            MessageType.SystemMessage => Color.Blue,
            MessageType.UserConnected => Color.Green,
            MessageType.UserDisconnected => Color.Orange,
            _ => Color.Black
        };

        // Mesajı ekle
        txtChatDisplay.SelectionStart = txtChatDisplay.TextLength;
        txtChatDisplay.SelectionLength = 0;
        txtChatDisplay.SelectionColor = messageColor;
        txtChatDisplay.AppendText(displayText + Environment.NewLine);
        txtChatDisplay.SelectionColor = txtChatDisplay.ForeColor;
        
        // En alta kaydır
        txtChatDisplay.ScrollToCaret();
    }

    /// <summary>
    /// Kullanıcı listesini günceller
    /// </summary>
    private void UpdateUserList(List<string> userList)
    {
        lstOnlineUsers.Items.Clear();
        foreach (string user in userList)
        {
            lstOnlineUsers.Items.Add(user);
        }
    }

    /// <summary>
    /// Bağlan/Bağlantıyı Kes butonu tıklandığında
    /// </summary>
    private async void btnConnect_Click(object sender, EventArgs e)
    {
        if (_chatClient.IsConnected)
        {
            // Bağlantıyı kes
            await _chatClient.DisconnectAsync();
        }
        else
        {
            // Bağlan
            await ConnectToServerAsync();
        }
    }

    /// <summary>
    /// Sunucuya bağlanmayı dener
    /// </summary>
    private async Task ConnectToServerAsync()
    {
        try
        {
            _isConnecting = true;
            btnConnect.Enabled = false;
            lblConnectionStatus.Text = "Bağlanıyor...";
            lblConnectionStatus.ForeColor = Color.Orange;

            string serverIP = txtServerIP.Text.Trim();
            string portText = txtPort.Text.Trim();
            string username = txtUsername.Text.Trim();

            if (!int.TryParse(portText, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçersiz port numarası (1-65535).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _isConnecting = false;
                UpdateConnectionStatus(false);
                return;
            }

            bool connected = await _chatClient.ConnectAsync(serverIP, port, username);
            
            if (connected)
            {
                txtChatDisplay.Clear();
                DisplayMessage(new SocketChatCommon.Message(MessageType.SystemMessage, "SİSTEM", "Sunucuya başarıyla bağlandınız."));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _isConnecting = false;
            UpdateConnectionStatus(false);
        }
    }

    /// <summary>
    /// Gönder butonu tıklandığında
    /// </summary>
    private async void btnSend_Click(object sender, EventArgs e)
    {
        await SendMessageAsync();
    }

    /// <summary>
    /// Mesaj textbox'ında Enter tuşuna basıldığında
    /// </summary>
    private async void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            await SendMessageAsync();
        }
    }

    /// <summary>
    /// Mesaj gönderir
    /// </summary>
    private async Task SendMessageAsync()
    {
        string message = txtMessage.Text.Trim();
        if (string.IsNullOrEmpty(message))
            return;

        bool sent = await _chatClient.SendMessageAsync(message);
        if (sent)
        {
            txtMessage.Clear();
            txtMessage.Focus();
        }
    }

    /// <summary>
    /// Form kapanırken çağrılır
    /// </summary>
    private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_chatClient.IsConnected)
        {
            await _chatClient.DisconnectAsync();
        }
        _chatClient?.Dispose();
    }
}
