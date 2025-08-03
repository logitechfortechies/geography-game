using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;

namespace Geography_game
{
    public enum AnswerShape { Rectangle, Circle, Triangle, Hexagon }

    public class ShapeButton : Button
    {
        public AnswerShape Shape { get; set; } = AnswerShape.Rectangle;

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            GraphicsPath path = new GraphicsPath();
            switch (Shape)
            {
                case AnswerShape.Circle:
                    path.AddEllipse(ClientRectangle);
                    break;
                case AnswerShape.Triangle:
                    path.AddPolygon(new[] {
                        new Point(Width / 2, 5),
                        new Point(Width - 5, Height - 5),
                        new Point(5, Height - 5)
                    });
                    break;
                case AnswerShape.Hexagon:
                    float w = Width - 10, h = Height - 10;
                    path.AddPolygon(new[] {
                        new Point((int)(w / 4) + 5, 5),
                        new Point((int)(3 * w / 4) + 5, 5),
                        new Point((int)w + 5, (int)(h / 2) + 5),
                        new Point((int)(3 * w / 4) + 5, (int)h + 5),
                        new Point((int)(w / 4) + 5, (int)h + 5),
                        new Point(5, (int)(h / 2) + 5)
                    });
                    break;
                default:
                    path.AddRectangle(ClientRectangle);
                    break;
            }
            this.Region = new Region(path);
            using (var pen = new Pen(Color.White, 3))
                pevent.Graphics.DrawPath(pen, path);
        }
    }

    public partial class PlayModeForm : Form
    {
        private QuizManager quizManager;
        private int currentQuestionIndex;
        private Label lblQuestion;
        private Label lblFeedback;
        private Button[] answerButtons;
        private TextBox txtOpenAnswer;
        private Button btnSubmit;
        private PictureBox pbQuestionImage;
        private Label lblQuestionCount;
        private int selectedAnswerIndex = -1;

        public PlayModeForm(QuizManager quizManager)
        {
            this.quizManager = quizManager;
            currentQuestionIndex = 0;
            quizManager.StartQuiz();
            InitializeComponent();
            LoadQuestion();
        }

        private void InitializeComponent()
        {
            var mainFont = new Font("Poppins Sans", 16, FontStyle.Bold);
            var titleFont = new Font("Poppins Sans", 26, FontStyle.Bold);
            var labelFont = new Font("Poppins Sans", 14, FontStyle.Bold);

            Text = "Geography Quiz - Play game";
            Size = new Size(1100, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(60, 0, 120);
            Font = mainFont;

            Label lblTitle = new Label
            {
                Text = "Geography Quiz - Play game",
                Location = new Point(0, 15),
                Size = new Size(1100, 50),
                Font = titleFont,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White
            };

            Panel leftPanel = new Panel
            {
                Location = new Point(40, 80),
                Size = new Size(600, 600),
                BackColor = Color.FromArgb(90, 0, 80, 120)
            };

            lblQuestion = new Label
            {
                Location = new Point(30, 20),
                Size = new Size(540, 70),
                Font = new Font("Poppins Sans", 20, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pbQuestionImage = new PictureBox
            {
                Location = new Point(30, 100),
                Size = new Size(540, 250),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            txtOpenAnswer = new TextBox
            {
                Location = new Point(30, 370),
                Size = new Size(540, 48),
                Font = new Font("Poppins Sans", 16),
                Visible = false
            };

            btnSubmit = new Button
            {
                Text = "Submit",
                Location = new Point(200, 440),
                Size = new Size(200, 55),
                BackColor = Color.MediumPurple,
                ForeColor = Color.White,
                Font = new Font("Poppins Sans", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            btnSubmit.Click += BtnSubmit_Click;

            lblFeedback = new Label
            {
                Location = new Point(30, 510),
                Size = new Size(540, 50),
                ForeColor = Color.Yellow,
                Font = new Font("Poppins Sans", 15, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            leftPanel.Controls.Add(lblQuestion);
            leftPanel.Controls.Add(pbQuestionImage);
            leftPanel.Controls.Add(txtOpenAnswer);
            leftPanel.Controls.Add(btnSubmit);
            leftPanel.Controls.Add(lblFeedback);

            Panel rightPanel = new Panel
            {
                Location = new Point(670, 80),
                Size = new Size(370, 600),
                BackColor = Color.FromArgb(90, 0, 80, 120)
            };

            lblQuestionCount = new Label
            {
                Text = "Question 1 / 1",
                Location = new Point(20, 30),
                Size = new Size(330, 40),
                ForeColor = Color.White,
                Font = new Font("Poppins Sans", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblInstructions = new Label
            {
                Text = "Enter your answer below and press Submit.\nFeedback will appear after each question.",
                Location = new Point(20, 90),
                Size = new Size(330, 60),
                ForeColor = Color.White,
                Font = new Font("Poppins Sans", 13)
            };

            rightPanel.Controls.Add(lblQuestionCount);
            rightPanel.Controls.Add(lblInstructions);

            Controls.Add(lblTitle);
            Controls.Add(leftPanel);
            Controls.Add(rightPanel);
        }

        private void LoadQuestion()
        {
            if (currentQuestionIndex < 0 || currentQuestionIndex >= quizManager.Questions.Count)
                return;

            var question = quizManager.Questions[currentQuestionIndex];
            lblQuestion.Text = question.Text;
            pbQuestionImage.Image = null;
            if (!string.IsNullOrEmpty(question.ImagePath) && File.Exists(question.ImagePath))
                pbQuestionImage.Image = Image.FromFile(question.ImagePath);

            lblFeedback.Text = "";
            lblQuestionCount.Text = $"Question {currentQuestionIndex + 1} / {quizManager.Questions.Count}";

            // Only show the answer TextBox and Submit button for all question types
            txtOpenAnswer.Visible = true;
            btnSubmit.Visible = true;
            txtOpenAnswer.Text = "";

            // For multiple choice and true/false, show options as a hint in the textbox placeholder (if desired)
            if (question is MultipleChoiceQuestion mcq)
            {
                txtOpenAnswer.PlaceholderText = string.Join(" / ", mcq.Options);
            }
            else if (question is TrueFalseQuestion)
            {
                txtOpenAnswer.PlaceholderText = "True / False";
            }
            else
            {
                txtOpenAnswer.PlaceholderText = "";
            }
        }

        private void ShowNextQuestion()
        {
            currentQuestionIndex++;
            if (currentQuestionIndex < quizManager.Questions.Count)
            {
                LoadQuestion();
            }
            else
            {
                MessageBox.Show($"Quiz complete! Your score: {quizManager.Score}/{quizManager.Questions.Count}", "Quiz Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            var question = quizManager.Questions[currentQuestionIndex];
            bool correct = question.CheckAnswer(txtOpenAnswer.Text);
            lblFeedback.Text = correct ? "Correct!" : $"Incorrect! Correct: {question.GetCorrectAnswer()}";
            quizManager.EvaluateAnswer(currentQuestionIndex, txtOpenAnswer.Text);
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1200 };
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                ShowNextQuestion();
            };
            timer.Start();
        }
    }
}
