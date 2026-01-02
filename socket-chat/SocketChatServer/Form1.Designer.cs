namespace SocketChatServer;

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
        btnStartStop = new Button();
        lblStatus = new Label();
        lblPort = new Label();
        txtPort = new TextBox();
        lblConnectedUsers = new Label();
        lstConnectedUsers = new ListBox();
        lblServerLog = new Label();
        txtServerLog = new TextBox();
        lblClientCount = new Label();
        SuspendLayout();
        // 
        // btnStartStop
        // 
        btnStartStop.BackColor = Color.FromArgb(0, 122, 204);
        btnStartStop.FlatAppearance.BorderSize = 0;
        btnStartStop.FlatStyle = FlatStyle.Flat;
        btnStartStop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStartStop.ForeColor = Color.White;
        btnStartStop.Location = new Point(12, 45);
        btnStartStop.Name = "btnStartStop";
        btnStartStop.Size = new Size(120, 35);
        btnStartStop.TabIndex = 0;
        btnStartStop.Text = "Sunucuyu Başlat";
        btnStartStop.UseVisualStyleBackColor = false;
        btnStartStop.Click += btnStartStop_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStatus.ForeColor = Color.Red;
        lblStatus.Location = new Point(150, 55);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(73, 15);
        lblStatus.TabIndex = 1;
        lblStatus.Text = "Durduruldu";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 9F);
        lblPort.Location = new Point(12, 15);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.TabIndex = 2;
        lblPort.Text = "Port:";
        // 
        // txtPort
        // 
        txtPort.Font = new Font("Segoe UI", 9F);
        txtPort.Location = new Point(50, 12);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(82, 23);
        txtPort.TabIndex = 3;
        txtPort.Text = "5000";
        txtPort.TextAlign = HorizontalAlignment.Center;
        // 
        // lblConnectedUsers
        // 
        lblConnectedUsers.AutoSize = true;
        lblConnectedUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConnectedUsers.Location = new Point(12, 95);
        lblConnectedUsers.Name = "lblConnectedUsers";
        lblConnectedUsers.Size = new Size(108, 15);
        lblConnectedUsers.TabIndex = 4;
        lblConnectedUsers.Text = "Bağlı Kullanıcılar:";
        // 
        // lstConnectedUsers
        // 
        lstConnectedUsers.Font = new Font("Segoe UI", 9F);
        lstConnectedUsers.FormattingEnabled = true;
        lstConnectedUsers.ItemHeight = 15;
        lstConnectedUsers.Location = new Point(12, 115);
        lstConnectedUsers.Name = "lstConnectedUsers";
        lstConnectedUsers.Size = new Size(200, 319);
        lstConnectedUsers.TabIndex = 5;
        // 
        // lblServerLog
        // 
        lblServerLog.AutoSize = true;
        lblServerLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblServerLog.Location = new Point(230, 95);
        lblServerLog.Name = "lblServerLog";
        lblServerLog.Size = new Size(79, 15);
        lblServerLog.TabIndex = 6;
        lblServerLog.Text = "Sunucu Log:";
        // 
        // txtServerLog
        // 
        txtServerLog.BackColor = Color.Black;
        txtServerLog.Font = new Font("Consolas", 8.25F);
        txtServerLog.ForeColor = Color.Lime;
        txtServerLog.Location = new Point(230, 115);
        txtServerLog.Multiline = true;
        txtServerLog.Name = "txtServerLog";
        txtServerLog.ReadOnly = true;
        txtServerLog.ScrollBars = ScrollBars.Vertical;
        txtServerLog.Size = new Size(558, 319);
        txtServerLog.TabIndex = 7;
        // 
        // lblClientCount
        // 
        lblClientCount.AutoSize = true;
        lblClientCount.Font = new Font("Segoe UI", 9F);
        lblClientCount.Location = new Point(300, 55);
        lblClientCount.Name = "lblClientCount";
        lblClientCount.Size = new Size(108, 15);
        lblClientCount.TabIndex = 8;
        lblClientCount.Text = "Bağlı İstemci: 0";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(240, 240, 240);
        ClientSize = new Size(800, 450);
        Controls.Add(lblClientCount);
        Controls.Add(txtServerLog);
        Controls.Add(lblServerLog);
        Controls.Add(lstConnectedUsers);
        Controls.Add(lblConnectedUsers);
        Controls.Add(txtPort);
        Controls.Add(lblPort);
        Controls.Add(lblStatus);
        Controls.Add(btnStartStop);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Socket Chat Server";
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnStartStop;
    private Label lblStatus;
    private Label lblPort;
    private TextBox txtPort;
    private Label lblConnectedUsers;
    private ListBox lstConnectedUsers;
    private Label lblServerLog;
    private TextBox txtServerLog;
    private Label lblClientCount;
}
