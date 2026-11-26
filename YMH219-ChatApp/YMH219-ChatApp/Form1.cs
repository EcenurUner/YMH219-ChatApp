using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_ChatApp;

public partial class Form1 : Form
{
    private ChatServer server;
    private ChatClient client;

    
    private TabControl tabMain;
    private TabPage tabClient;
    private TabPage tabServer;

    
    private Panel pnlClientTop;
    private FlowLayoutPanel flowClientControls;
    private TextBox txtServerIp;
    private TextBox txtClientPort;
    private TextBox txtUsername;
    private Button btnClientConnect;
    private Button btnClientDisconnect;
    private Label lblClientStatus;

    private ListBox lstChatMessages;
    private Panel pnlClientBottom;
    private TextBox txtMessageInput;
    private Button btnSendMessage;
    private Button btnSaveChat;

    
    private Panel pnlServerTop;
    private FlowLayoutPanel flowServerControls;
    private TextBox txtServerPort;
    private Button btnStartServer;
    private Button btnStopServer;
    private Label lblServerStatus;

    private ListBox lstConnectedClients;
    private ListBox lstServerLogs;

    public Form1()
    {
        InitializeComponent();
        this.Controls.Clear(); 

        server = new ChatServer();
        client = new ChatClient();

        InitializeCustomUI();
        BindEvents();
    }

    private void InitializeCustomUI()
    {
        this.Text = "YMH219 - İstemci-Sunucu Chat Uygulaması";
        this.Size = new Size(980, 680);
        this.MinimumSize = new Size(880, 580);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.BackColor = Color.FromArgb(245, 247, 250);

        tabMain = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold)
        };

        tabClient = new TabPage("💬 Sohbet Odası (İstemci)");
        tabServer = new TabPage("🖥️ Sunucu Yönetimi (Server)");

        SetupClientTab();
        SetupServerTab();

        tabMain.TabPages.Add(tabClient);
        tabMain.TabPages.Add(tabServer);

        this.Controls.Add(tabMain);
    }

    private void SetupClientTab()
    {
        tabClient.BackColor = Color.FromArgb(248, 250, 252);

        
        pnlClientTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 95,
            BackColor = Color.FromArgb(33, 43, 54),
            Padding = new Padding(12, 10, 12, 5)
        };

        flowClientControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            BackColor = Color.Transparent,
            WrapContents = false,
            AutoSize = false
        };

        Label lblIp = CreateFlowLabel("Sunucu IP:");
        txtServerIp = new TextBox { Text = "127.0.0.1", Width = 105, Margin = new Padding(0, 5, 12, 0) };

        Label lblPort = CreateFlowLabel("Port:");
        txtClientPort = new TextBox { Text = "5000", Width = 55, Margin = new Padding(0, 5, 12, 0) };

        Label lblUser = CreateFlowLabel("Kullanıcı Adı:");
        txtUsername = new TextBox { Text = "Ecenur", Width = 115, Margin = new Padding(0, 5, 15, 0) };

        btnClientConnect = CreateFlowButton("🔗 Bağlan", Color.FromArgb(16, 185, 129), 95);
        btnClientConnect.Click += async (s, e) => await ConnectClientAction();

        btnClientDisconnect = CreateFlowButton("❌ Kes", Color.FromArgb(239, 68, 68), 85);
        btnClientDisconnect.Enabled = false;
        btnClientDisconnect.Click += (s, e) => client.Disconnect();

        flowClientControls.Controls.AddRange(new Control[] {
            lblIp, txtServerIp, lblPort, txtClientPort, lblUser, txtUsername,
            btnClientConnect, btnClientDisconnect
        });

        lblClientStatus = new Label
        {
            Text = "■ BAĞLANTI DURUMU: BAĞLI DEĞİL",
            ForeColor = Color.FromArgb(248, 113, 113),
            Dock = DockStyle.Bottom,
            Height = 30,
            Padding = new Padding(5, 5, 0, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        pnlClientTop.Controls.Add(lblClientStatus);
        pnlClientTop.Controls.Add(flowClientControls);

        
        pnlClientBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 65,
            BackColor = Color.White,
            Padding = new Padding(15, 12, 15, 12)
        };

        txtMessageInput = new TextBox
        {
            Location = new Point(15, 16),
            Width = 650,
            Font = new Font("Segoe UI", 10.5f),
            PlaceholderText = "Mesajınızı buraya yazın ve Enter'a basın..."
        };
        txtMessageInput.KeyDown += async (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendMessageAction();
            }
        };

        btnSendMessage = CreateButton("Gönder 🚀", Color.FromArgb(37, 99, 235), 680, 14, 110);
        btnSendMessage.Click += async (s, e) => await SendMessageAction();

        btnSaveChat = CreateButton("💾 Kaydet", Color.FromArgb(100, 116, 139), 805, 14, 100);
        btnSaveChat.Click += (s, e) => SaveChatHistoryAction();

        pnlClientBottom.Controls.AddRange(new Control[] { txtMessageInput, btnSendMessage, btnSaveChat });

        
        lstChatMessages = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10.5f),
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(241, 245, 249),
            BorderStyle = BorderStyle.None,
            IntegralHeight = false
        };

        tabClient.Controls.Add(lstChatMessages);
        tabClient.Controls.Add(pnlClientBottom);
        tabClient.Controls.Add(pnlClientTop);
    }

    private void SetupServerTab()
    {
        tabServer.BackColor = Color.FromArgb(248, 250, 252);

        
        pnlServerTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = Color.FromArgb(33, 43, 54),
            Padding = new Padding(15, 15, 15, 10)
        };

        flowServerControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false
        };

        Label lblPort = CreateFlowLabel("Dinlenecek Port:");
        txtServerPort = new TextBox { Text = "5000", Width = 70, Margin = new Padding(0, 5, 15, 0) };

        btnStartServer = CreateFlowButton("▶ Sunucuyu Başlat", Color.FromArgb(16, 185, 129), 150);
        btnStartServer.Click += async (s, e) => await StartServerAction();

        btnStopServer = CreateFlowButton("⏹ Sunucuyu Durdur", Color.FromArgb(239, 68, 68), 150);
        btnStopServer.Enabled = false;
        btnStopServer.Click += (s, e) => server.Stop();

        lblServerStatus = new Label
        {
            Text = "■ SUNUCU: KAPALI",
            ForeColor = Color.FromArgb(248, 113, 113),
            AutoSize = true,
            Margin = new Padding(15, 8, 0, 0),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold)
        };

        flowServerControls.Controls.AddRange(new Control[] {
            lblPort, txtServerPort, btnStartServer, btnStopServer, lblServerStatus
        });

        pnlServerTop.Controls.Add(flowServerControls);

        
        SplitContainer split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 330,
            BackColor = Color.FromArgb(226, 232, 240)
        };

        
        Panel pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        Label lblClientsTitle = new Label
        {
            Text = "👥 Bağlı İstemciler",
            Dock = DockStyle.Top,
            Height = 35,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        };
        lstConnectedClients = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(248, 250, 252)
        };
        pnlLeft.Controls.Add(lstConnectedClients);
        pnlLeft.Controls.Add(lblClientsTitle);
        split.Panel1.Controls.Add(pnlLeft);

        
        Panel pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        Label lblLogsTitle = new Label
        {
            Text = "📜 Sunucu Olay Günlüğü (Log)",
            Dock = DockStyle.Top,
            Height = 35,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        };
        lstServerLogs = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9.5f),
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(226, 232, 240),
            BorderStyle = BorderStyle.None,
            IntegralHeight = false
        };
        pnlRight.Controls.Add(lstServerLogs);
        pnlRight.Controls.Add(lblLogsTitle);
        split.Panel2.Controls.Add(pnlRight);

        tabServer.Controls.Add(split);
        tabServer.Controls.Add(pnlServerTop);
    }

    private void BindEvents()
    {
        server.LogMessage += msg =>
        {
            this.BeginInvoke(() =>
            {
                lstServerLogs.Items.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
                lstServerLogs.SelectedIndex = lstServerLogs.Items.Count - 1;
            });
        };

        server.ClientListChanged += clients =>
        {
            this.BeginInvoke(() =>
            {
                lstConnectedClients.Items.Clear();
                foreach (var c in clients)
                {
                    lstConnectedClients.Items.Add($"{c.Username} ({c.EndPoint}) - {c.ConnectTime:HH:mm:ss}");
                }
            });
        };

        client.Connected += () =>
        {
            this.BeginInvoke(() =>
            {
                lblClientStatus.Text = "● BAĞLANTI DURUMU: BAĞLANDI";
                lblClientStatus.ForeColor = Color.FromArgb(52, 211, 153);
                btnClientConnect.Enabled = false;
                btnClientDisconnect.Enabled = true;
                txtUsername.Enabled = false;
                txtServerIp.Enabled = false;
                txtClientPort.Enabled = false;
            });
        };

        client.Disconnected += () =>
        {
            this.BeginInvoke(() =>
            {
                lblClientStatus.Text = "■ BAĞLANTI DURUMU: BAĞLI DEĞİL";
                lblClientStatus.ForeColor = Color.FromArgb(248, 113, 113);
                btnClientConnect.Enabled = true;
                btnClientDisconnect.Enabled = false;
                txtUsername.Enabled = true;
                txtServerIp.Enabled = true;
                txtClientPort.Enabled = true;
            });
        };

        client.MessageReceived += msg =>
        {
            this.BeginInvoke(() =>
            {
                lstChatMessages.Items.Add(msg.ToString());
                lstChatMessages.SelectedIndex = lstChatMessages.Items.Count - 1;
            });
        };

        client.ErrorOccurred += err =>
        {
            this.BeginInvoke(() =>
            {
                MessageBox.Show(err, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        };
    }

    private async Task StartServerAction()
    {
        if (int.TryParse(txtServerPort.Text.Trim(), out int port))
        {
            btnStartServer.Enabled = false;
            btnStopServer.Enabled = true;
            txtServerPort.Enabled = false;
            lblServerStatus.Text = $"● SUNUCU: AKTİF (Port: {port})";
            lblServerStatus.ForeColor = Color.FromArgb(52, 211, 153);

            _ = server.StartAsync(port);
        }
        else
        {
            MessageBox.Show("Lütfen geçerli bir port numarası girin (Örn: 5000).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ConnectClientAction()
    {
        string host = txtServerIp.Text.Trim();
        string user = txtUsername.Text.Trim();

        if (string.IsNullOrWhiteSpace(user))
        {
            MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (int.TryParse(txtClientPort.Text.Trim(), out int port))
        {
            lblClientStatus.Text = "⏳ Bağlanılıyor...";
            lblClientStatus.ForeColor = Color.FromArgb(250, 204, 21);
            await client.ConnectAsync(host, port, user);
        }
        else
        {
            MessageBox.Show("Geçerli bir port numarası giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task SendMessageAction()
    {
        string text = txtMessageInput.Text;
        if (!string.IsNullOrWhiteSpace(text))
        {
            bool ok = await client.SendMessageAsync(text);
            if (ok)
            {
                txtMessageInput.Clear();
                txtMessageInput.Focus();
            }
        }
    }

    private void SaveChatHistoryAction()
    {
        if (lstChatMessages.Items.Count == 0)
        {
            MessageBox.Show("Kaydedilecek herhangi bir mesaj bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Metin Dosyaları (*.txt)|*.txt";
            sfd.FileName = $"SohbetGecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("==================================================");
                        sw.WriteLine("           YMH219 CHAT APP SOHBET GEÇMİŞİ        ");
                        sw.WriteLine($" Tarih: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                        sw.WriteLine("==================================================");
                        sw.WriteLine();

                        foreach (var item in lstChatMessages.Items)
                        {
                            sw.WriteLine(item.ToString());
                        }
                    }
                    MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private Label CreateFlowLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Color.White,
            Margin = new Padding(0, 8, 4, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
    }

    private Button CreateFlowButton(string text, Color bg, int width = 100)
    {
        Button btn = new Button
        {
            Text = text,
            Size = new Size(width, 32),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(4, 3, 6, 0),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private Button CreateButton(string text, Color bg, int x, int y, int width = 100)
    {
        Button btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 32),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}