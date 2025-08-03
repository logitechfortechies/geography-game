using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace Geography_game
{
    public partial class MainForm : Form
    {
        private QuizManager quizManager;
        private Label lblTitle;
        private Panel mainPanel;
        private Button btnCreate;
        private Button btnPlay;
        private Button btnAchievement;
        private Button btnSettings;
        private ToolTip toolTip;
        private PictureBox pbBackground;

        public MainForm()
        {
            quizManager = new QuizManager();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Use Poppins Sans font for all controls
            var mainFont = new Font("Poppins", 16, FontStyle.Bold); // Use "Poppins" or a system font
            var titleFont = new Font("Poppins", 32, FontStyle.Bold);
            var btnFont = new Font("Poppins", 14, FontStyle.Bold);

            Text = "Geography Quiz - Main Menu";
            Size = new Size(950, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(60, 0, 120);
            Font = mainFont;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            toolTip = new ToolTip();

            // Background image (covers the whole form)
            pbBackground = new PictureBox
            {
                Location = new Point(0, 0),
                Size = this.ClientSize,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            string imagePath = "Resource pack\\bg map.png";
            try
            {
                if (System.IO.File.Exists(imagePath))
                {
                    pbBackground.Image = Image.FromFile(imagePath);
                }
                else
                {
                    imagePath = "C:\\Users\\lelon\\OneDrive\\Desktop\\Project Geography\\Resource pack\\bg map.png";
                    if (System.IO.File.Exists(imagePath))
                        pbBackground.Image = Image.FromFile(imagePath);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Could not load main image: {ex.Message}");
            }
            Controls.Add(pbBackground);
            pbBackground.SendToBack();

            // Title label
            lblTitle = new Label
            {
                Text = "Geography Quiz",
                Location = new Point(0, 30),
                Size = new Size(950, 60),
                Font = titleFont,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(120, 0, 0, 0)
            };
            Controls.Add(lblTitle);

            // Main panel for buttons
            mainPanel = new Panel
            {
                Location = new Point(275, 140),
                Size = new Size(400, 400),
                BackColor = Color.FromArgb(180, 0, 80, 120)
            };
            Controls.Add(mainPanel);

            // Button style
            Color btnBack = Color.FromArgb(255, 221, 51);
            Color btnBorder = Color.FromArgb(255, 80, 40, 40);
            Color btnFore = Color.FromArgb(255, 80, 40, 40);

            // Create Button
            btnCreate = new Button
            {
                Text = "Create",
                Size = new Size(260, 60),
                Location = new Point(70, 30),
                BackColor = btnBack,
                ForeColor = btnFore,
                Font = btnFont,
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };
            btnCreate.FlatAppearance.BorderColor = btnBorder;
            btnCreate.FlatAppearance.BorderSize = 3;
            btnCreate.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 240, 180);
            btnCreate.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 200, 120);
            btnCreate.Click += BtnCreate_Click;
            toolTip.SetToolTip(btnCreate, "Create and edit your own questions.");
            mainPanel.Controls.Add(btnCreate);

            // Play Button
            btnPlay = new Button
            {
                Text = "Play",
                Size = new Size(260, 60),
                Location = new Point(70, 110),
                BackColor = btnBack,
                ForeColor = btnFore,
                Font = btnFont,
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };
            btnPlay.FlatAppearance.BorderColor = btnBorder;
            btnPlay.FlatAppearance.BorderSize = 3;
            btnPlay.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 240, 180);
            btnPlay.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 200, 120);
            btnPlay.Click += BtnPlay_Click;
            toolTip.SetToolTip(btnPlay, "Start the quiz game!");
            mainPanel.Controls.Add(btnPlay);

            // Achievement Button
            btnAchievement = new Button
            {
                Text = "Achievements",
                Size = new Size(260, 60),
                Location = new Point(70, 190),
                BackColor = btnBack,
                ForeColor = btnFore,
                Font = btnFont,
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };
            btnAchievement.FlatAppearance.BorderColor = btnBorder;
            btnAchievement.FlatAppearance.BorderSize = 3;
            btnAchievement.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 240, 180);
            btnAchievement.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 200, 120);
            btnAchievement.Click += BtnAchievement_Click;
            toolTip.SetToolTip(btnAchievement, "View your achievements and badges.");
            mainPanel.Controls.Add(btnAchievement);

            // Settings Button
            btnSettings = new Button
            {
                Text = "Settings",
                Size = new Size(260, 60),
                Location = new Point(70, 270),
                BackColor = btnBack,
                ForeColor = btnFore,
                Font = btnFont,
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };
            btnSettings.FlatAppearance.BorderColor = btnBorder;
            btnSettings.FlatAppearance.BorderSize = 3;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 240, 180);
            btnSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 200, 120);
            btnSettings.Click += BtnSettings_Click;
            toolTip.SetToolTip(btnSettings, "Adjust game settings.");
            mainPanel.Controls.Add(btnSettings);

            // Resize event to keep background image covering the form
            this.Resize += (s, e) =>
            {
                pbBackground.Size = this.ClientSize;
            };

            // Bring title and buttons panel to front
            lblTitle.BringToFront();
            mainPanel.BringToFront();
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            using (var createForm = new CreateModeForm(quizManager))
            {
                createForm.ShowDialog();
            }
        }

        private void BtnPlay_Click(object? sender, EventArgs e)
        {
            if (quizManager.Questions.Count == 0)
            {
                MessageBox.Show("No questions available. Please add questions in Create Mode.", "No Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var playForm = new PlayModeForm(quizManager))
            {
                playForm.ShowDialog();
            }
        }

        private void BtnAchievement_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Achievements feature coming soon!", "Achievements");
        }

        private void BtnSettings_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Settings dialog would appear here.", "Settings");
        }
    }
}