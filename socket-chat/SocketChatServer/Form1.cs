using SocketChatCommon;

namespace SocketChatServer;

public partial class Form1 : Form
{
    private ChatServer? _chatServer;

    public Form1()
    {
        InitializeComponent();
        InitializeServer();
    }

    private void InitializeServer()
    {
        _chatServer = new ChatServer();
        
        // Event handler'ları bağla
        _chatServer.StatusChanged += OnServerStatusChanged;
        _chatServer.LogReceived += OnLogReceived;
        _chatServer.ClientListUpdated += OnClientListUpdated;
        
        // UI'ı başlangıç durumuna getir
        UpdateUI();
    }

    private void OnServerStatusChanged(string status)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<string>(OnServerStatusChanged), status);
            return;
        }

        lblStatus.Text = status;
        lblStatus.ForeColor = status == "Çalışıyor" ? Color.Green : Color.Red;
        UpdateUI();
    }

    private void OnLogReceived(string logMessage)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<string>(OnLogReceived), logMessage);
            return;
        }

        txtServerLog.AppendText(logMessage + Environment.NewLine);
        txtServerLog.SelectionStart = txtServerLog.Text.Length;
        txtServerLog.ScrollToCaret();
    }

    private void OnClientListUpdated(List<string> usernames)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<List<string>>(OnClientListUpdated), usernames);
            return;
        }

        lstConnectedUsers.Items.Clear();
        foreach (string username in usernames)
        {
            lstConnectedUsers.Items.Add(username);
        }

        lblClientCount.Text = $"Bağlı İstemci: {usernames.Count}";
    }

    private async void btnStartStop_Click(object sender, EventArgs e)
    {
        try
        {
            if (_chatServer?.IsRunning == true)
            {
                // Sunucuyu durdur
                await _chatServer!.StopAsync();
            }
            else
            {
                // Port numarasını kontrol et
                if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
                {
                    MessageBox.Show("Geçerli bir port numarası girin (1-65535).", "Hata", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Sunucuyu başlat
                bool success = await _chatServer!.StartAsync(port);
                if (!success)
                {
                    MessageBox.Show("Sunucu başlatılamadı. Port zaten kullanımda olabilir.", "Hata", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateUI()
    {
        bool isRunning = _chatServer?.IsRunning == true;
        
        btnStartStop.Text = isRunning ? "Sunucuyu Durdur" : "Sunucuyu Başlat";
        btnStartStop.BackColor = isRunning ? Color.FromArgb(220, 53, 69) : Color.FromArgb(0, 122, 204);
        txtPort.Enabled = !isRunning;
        
        if (!isRunning)
        {
            lstConnectedUsers.Items.Clear();
            lblClientCount.Text = "Bağlı İstemci: 0";
        }
    }

    private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_chatServer?.IsRunning == true)
        {
            var result = MessageBox.Show("Sunucu çalışıyor. Kapatmak istediğinizden emin misiniz?", 
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            // Sunucuyu durdur
            await _chatServer!.StopAsync();
        }

        _chatServer?.Dispose();
    }
}
