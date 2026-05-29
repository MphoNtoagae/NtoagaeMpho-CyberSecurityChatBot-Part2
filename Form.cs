using System;
using System.Drawing;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace CybersecurityChatbot // Make sure this matches ChatbotEngine.cs
{
    public partial class Form1 : Form
    {
        private ChatbotEngine chatbot; // This will work once ChatbotEngine.cs is added
        private SpeechSynthesizer speechSynthesizer;
        private bool isVoiceEnabled = true;

        // UI Components - declare these as nullable to fix CS8618
        private TextBox? txtUserInput;
        private Button? btnSend;
        private Button? btnVoiceToggle;
        private RichTextBox? rtxtChatHistory;
        private Label? lblStatus;
        private Panel? headerPanel;

        public Form1()
        {
            InitializeComponent();
            InitializeChatbot();
            PlayGreeting();
        }

        private void InitializeComponent()
        {
            this.Text = "Cybersecurity Awareness Chatbot";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 25, 35);

            // Header Panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(0, 40, 60)
            };

            // ASCII Art
            Label asciiLabel = new Label
            {
                Text = "╔══════════════════════════════╗\r\n║ 🔒 CYBER SHIELD BOT 🤖 ║\r\n╚══════════════════════════════╝",
                ForeColor = Color.Cyan,
                Font = new Font("Consolas", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 25),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(asciiLabel);

            Label titleLabel = new Label
            {
                Text = "Cybersecurity Awareness Assistant",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(280, 35),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            // Chat History
            rtxtChatHistory = new RichTextBox
            {
                Location = new Point(20, 120),
                Size = new Size(840, 420),
                ReadOnly = true,
                BackColor = Color.FromArgb(20, 30, 40),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            // User Input
            txtUserInput = new TextBox
            {
                Location = new Point(20, 560),
                Size = new Size(650, 30),
                BackColor = Color.FromArgb(30, 40, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11)
            };
            txtUserInput.KeyDown += TxtUserInput_KeyDown;

            // Send Button
            btnSend = new Button
            {
                Text = "📤 SEND",
                Location = new Point(680, 558),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(0, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSend.Click += BtnSend_Click;

            // Voice Toggle Button
            btnVoiceToggle = new Button
            {
                Text = "🔊 VOICE ON",
                Location = new Point(780, 558),
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(50, 50, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnVoiceToggle.Click += BtnVoiceToggle_Click;

            // Status Label
            lblStatus = new Label
            {
                Text = "✅ Ready | Type 'help' for commands",
                Location = new Point(20, 610),
                Size = new Size(500, 25),
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 9)
            };

            // Add all controls
            this.Controls.Add(headerPanel);
            this.Controls.Add(rtxtChatHistory);
            this.Controls.Add(txtUserInput);
            this.Controls.Add(btnSend);
            this.Controls.Add(btnVoiceToggle);
            this.Controls.Add(lblStatus);
        }

        private void InitializeChatbot()
        {
            chatbot = new ChatbotEngine();
            speechSynthesizer = new SpeechSynthesizer();
            try
            {
                speechSynthesizer.SelectVoiceByHints(VoiceGender.Female, VoiceAge.Adult);
            }
            catch { }
        }

        private void PlayGreeting()
        {
            string greeting = "Welcome to Cyber Shield Bot. I'm here to help you stay safe online. Type help to see what I can do.";
            AddBotMessage(greeting);
            if (isVoiceEnabled)
            {
                try { speechSynthesizer.SpeakAsync(greeting); } catch { }
            }
        }

        private void TxtUserInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                BtnSend_Click(sender, e);
        }

        private void BtnSend_Click(object? sender, EventArgs e)
        {
            if (txtUserInput == null) return;

            string userInput = txtUserInput.Text.Trim();
            if (string.IsNullOrEmpty(userInput)) return;

            AddUserMessage(userInput);
            txtUserInput.Clear();

            string response = chatbot.ProcessInput(userInput);
            AddBotMessage(response);

            if (isVoiceEnabled)
            {
                try { speechSynthesizer.SpeakAsync(response); } catch { }
            }

            UpdateStatus();
        }

        private void BtnVoiceToggle_Click(object? sender, EventArgs e)
        {
            isVoiceEnabled = !isVoiceEnabled;
            if (btnVoiceToggle != null)
            {
                btnVoiceToggle.Text = isVoiceEnabled ? "🔊 VOICE ON" : "🔇 VOICE OFF";
                btnVoiceToggle.BackColor = isVoiceEnabled ? Color.FromArgb(50, 50, 70) : Color.FromArgb(100, 40, 40);
            }
        }

        private void AddUserMessage(string message)
        {
            if (rtxtChatHistory == null) return;

            rtxtChatHistory.SelectionColor = Color.LightGreen;
            rtxtChatHistory.AppendText($"\n👤 You: {message}\n");
            rtxtChatHistory.ScrollToCaret();
        }

        private void AddBotMessage(string message)
        {
            if (rtxtChatHistory == null) return;

            rtxtChatHistory.SelectionColor = Color.Cyan;
            rtxtChatHistory.AppendText($"🤖 CyberBot: {message}\n\n");
            rtxtChatHistory.ScrollToCaret();
        }

        private void UpdateStatus()
        {
            if (lblStatus != null)
            {
                lblStatus.Text = $"✅ Active | Memory: {chatbot.GetMemoryStatus()}";
            }
        }
    }
}