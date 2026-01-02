namespace SocketChatClient;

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
        this.grpConnection = new System.Windows.Forms.GroupBox();
        this.btnConnect = new System.Windows.Forms.Button();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.lblUsername = new System.Windows.Forms.Label();
        this.txtPort = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.txtServerIP = new System.Windows.Forms.TextBox();
        this.lblServerIP = new System.Windows.Forms.Label();
        this.lblConnectionStatus = new System.Windows.Forms.Label();
        this.grpChat = new System.Windows.Forms.GroupBox();
        this.txtChatDisplay = new System.Windows.Forms.RichTextBox();
        this.grpMessage = new System.Windows.Forms.GroupBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.txtMessage = new System.Windows.Forms.TextBox();
        this.grpUsers = new System.Windows.Forms.GroupBox();
        this.lstOnlineUsers = new System.Windows.Forms.ListBox();
        this.grpConnection.SuspendLayout();
        this.grpChat.SuspendLayout();
        this.grpMessage.SuspendLayout();
        this.grpUsers.SuspendLayout();
        this.SuspendLayout();
        // 
        // grpConnection
        // 
        this.grpConnection.Controls.Add(this.lblConnectionStatus);
        this.grpConnection.Controls.Add(this.btnConnect);
        this.grpConnection.Controls.Add(this.txtUsername);
        this.grpConnection.Controls.Add(this.lblUsername);
        this.grpConnection.Controls.Add(this.txtPort);
        this.grpConnection.Controls.Add(this.lblPort);
        this.grpConnection.Controls.Add(this.txtServerIP);
        this.grpConnection.Controls.Add(this.lblServerIP);
        this.grpConnection.Location = new System.Drawing.Point(12, 12);
        this.grpConnection.Name = "grpConnection";
        this.grpConnection.Size = new System.Drawing.Size(776, 80);
        this.grpConnection.TabIndex = 0;
        this.grpConnection.TabStop = false;
        this.grpConnection.Text = "Bağlantı";
        // 
        // btnConnect
        // 
        this.btnConnect.Location = new System.Drawing.Point(695, 19);
        this.btnConnect.Name = "btnConnect";
        this.btnConnect.Size = new System.Drawing.Size(75, 50);
        this.btnConnect.TabIndex = 6;
        this.btnConnect.Text = "Bağlan";
        this.btnConnect.UseVisualStyleBackColor = true;
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        // 
        // txtUsername
        // 
        this.txtUsername.Location = new System.Drawing.Point(520, 19);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new System.Drawing.Size(169, 23);
        this.txtUsername.TabIndex = 5;
        this.txtUsername.Text = "Kullanıcı1";
        // 
        // lblUsername
        // 
        this.lblUsername.AutoSize = true;
        this.lblUsername.Location = new System.Drawing.Point(445, 22);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new System.Drawing.Size(69, 15);
        this.lblUsername.TabIndex = 4;
        this.lblUsername.Text = "Kullanıcı Adı:";
        // 
        // txtPort
        // 
        this.txtPort.Location = new System.Drawing.Point(350, 19);
        this.txtPort.Name = "txtPort";
        this.txtPort.Size = new System.Drawing.Size(89, 23);
        this.txtPort.TabIndex = 3;
        this.txtPort.Text = "8888";
        // 
        // lblPort
        // 
        this.lblPort.AutoSize = true;
        this.lblPort.Location = new System.Drawing.Point(315, 22);
        this.lblPort.Name = "lblPort";
        this.lblPort.Size = new System.Drawing.Size(32, 15);
        this.lblPort.TabIndex = 2;
        this.lblPort.Text = "Port:";
        // 
        // txtServerIP
        // 
        this.txtServerIP.Location = new System.Drawing.Point(80, 19);
        this.txtServerIP.Name = "txtServerIP";
        this.txtServerIP.Size = new System.Drawing.Size(229, 23);
        this.txtServerIP.TabIndex = 1;
        this.txtServerIP.Text = "127.0.0.1";
        // 
        // lblServerIP
        // 
        this.lblServerIP.AutoSize = true;
        this.lblServerIP.Location = new System.Drawing.Point(6, 22);
        this.lblServerIP.Name = "lblServerIP";
        this.lblServerIP.Size = new System.Drawing.Size(68, 15);
        this.lblServerIP.TabIndex = 0;
        this.lblServerIP.Text = "Sunucu IP:";
        // 
        // lblConnectionStatus
        // 
        this.lblConnectionStatus.AutoSize = true;
        this.lblConnectionStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblConnectionStatus.ForeColor = System.Drawing.Color.Red;
        this.lblConnectionStatus.Location = new System.Drawing.Point(6, 50);
        this.lblConnectionStatus.Name = "lblConnectionStatus";
        this.lblConnectionStatus.Size = new System.Drawing.Size(108, 15);
        this.lblConnectionStatus.TabIndex = 7;
        this.lblConnectionStatus.Text = "Bağlantı Kesildi";
        // 
        // grpChat
        // 
        this.grpChat.Controls.Add(this.txtChatDisplay);
        this.grpChat.Location = new System.Drawing.Point(12, 98);
        this.grpChat.Name = "grpChat";
        this.grpChat.Size = new System.Drawing.Size(580, 300);
        this.grpChat.TabIndex = 1;
        this.grpChat.TabStop = false;
        this.grpChat.Text = "Sohbet";
        // 
        // txtChatDisplay
        // 
        this.txtChatDisplay.BackColor = System.Drawing.Color.White;
        this.txtChatDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtChatDisplay.Location = new System.Drawing.Point(3, 19);
        this.txtChatDisplay.Name = "txtChatDisplay";
        this.txtChatDisplay.ReadOnly = true;
        this.txtChatDisplay.Size = new System.Drawing.Size(574, 278);
        this.txtChatDisplay.TabIndex = 0;
        this.txtChatDisplay.Text = "";
        // 
        // grpMessage
        // 
        this.grpMessage.Controls.Add(this.btnSend);
        this.grpMessage.Controls.Add(this.txtMessage);
        this.grpMessage.Location = new System.Drawing.Point(12, 404);
        this.grpMessage.Name = "grpMessage";
        this.grpMessage.Size = new System.Drawing.Size(580, 55);
        this.grpMessage.TabIndex = 2;
        this.grpMessage.TabStop = false;
        this.grpMessage.Text = "Mesaj Gönder";
        // 
        // btnSend
        // 
        this.btnSend.Enabled = false;
        this.btnSend.Location = new System.Drawing.Point(499, 19);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new System.Drawing.Size(75, 23);
        this.btnSend.TabIndex = 1;
        this.btnSend.Text = "Gönder";
        this.btnSend.UseVisualStyleBackColor = true;
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        // 
        // txtMessage
        // 
        this.txtMessage.Enabled = false;
        this.txtMessage.Location = new System.Drawing.Point(6, 19);
        this.txtMessage.MaxLength = 500;
        this.txtMessage.Name = "txtMessage";
        this.txtMessage.Size = new System.Drawing.Size(487, 23);
        this.txtMessage.TabIndex = 0;
        this.txtMessage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMessage_KeyPress);
        // 
        // grpUsers
        // 
        this.grpUsers.Controls.Add(this.lstOnlineUsers);
        this.grpUsers.Location = new System.Drawing.Point(598, 98);
        this.grpUsers.Name = "grpUsers";
        this.grpUsers.Size = new System.Drawing.Size(190, 361);
        this.grpUsers.TabIndex = 3;
        this.grpUsers.TabStop = false;
        this.grpUsers.Text = "Çevrimiçi Kullanıcılar";
        // 
        // lstOnlineUsers
        // 
        this.lstOnlineUsers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstOnlineUsers.FormattingEnabled = true;
        this.lstOnlineUsers.ItemHeight = 15;
        this.lstOnlineUsers.Location = new System.Drawing.Point(3, 19);
        this.lstOnlineUsers.Name = "lstOnlineUsers";
        this.lstOnlineUsers.Size = new System.Drawing.Size(184, 339);
        this.lstOnlineUsers.TabIndex = 0;
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 471);
        this.Controls.Add(this.grpUsers);
        this.Controls.Add(this.grpMessage);
        this.Controls.Add(this.grpChat);
        this.Controls.Add(this.grpConnection);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Socket Chat Client";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
        this.grpConnection.ResumeLayout(false);
        this.grpConnection.PerformLayout();
        this.grpChat.ResumeLayout(false);
        this.grpMessage.ResumeLayout(false);
        this.grpMessage.PerformLayout();
        this.grpUsers.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConnection;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Label lblUsername;
    private System.Windows.Forms.TextBox txtPort;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.TextBox txtServerIP;
    private System.Windows.Forms.Label lblServerIP;
    private System.Windows.Forms.Label lblConnectionStatus;
    private System.Windows.Forms.GroupBox grpChat;
    private System.Windows.Forms.RichTextBox txtChatDisplay;
    private System.Windows.Forms.GroupBox grpMessage;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.TextBox txtMessage;
    private System.Windows.Forms.GroupBox grpUsers;
    private System.Windows.Forms.ListBox lstOnlineUsers;
}
