using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Media;

namespace Цветен_свят
{
    public partial class Level2Form : Form
    {
        private void PlaySound(string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "Resources", fileName);
            if (File.Exists(path))
            {
                SoundPlayer player = new SoundPlayer(path);
                player.Play();
            }
        }

        private List<List<string>> shapeLevels = new List<List<string>>
        {
            new List<string> { "Кръг", "Квадрат", "Триъгълник" },
            new List<string> { "Сърце", "Звезда", "Правоъгълник", "Овал" },
            new List<string> { "Ромб", "Кръст", "Петоъгълник", "Шестоъгълник" }
        };

        private HashSet<string> usedShapes = new HashSet<string>();
        private string correctShape;
        private int currentDifficulty = 1;
        private int maxDifficulty = 10;
        private int score = 0;
        private int previousScore = 0;
        private Random rand = new Random();
        private Brush shapeBrush = Brushes.Blue;
        private Dictionary<int, int> difficultyErrors = new Dictionary<int, int>();
        private bool hasLostPointsThisLevel = false;
        private Timer levelTimer;

        public Level2Form()
        {
            InitializeComponent();
            PlaySound("ново ниво форма 2.wav");
        }

        private void Level2Form_Load(object sender, EventArgs e)
        {
            StartNewQuestion();
        }

        private void SetOptionsEnabled(bool enabled)
        {
            btnOption1.Enabled = enabled;
            btnOption2.Enabled = enabled;
            btnOption3.Enabled = enabled;
        }

        private List<string> GetAvailableShapes()
        {
            List<string> result = new List<string>();
            for (int i = 0; i < Math.Min(currentDifficulty, shapeLevels.Count); i++)
            {
                result.AddRange(shapeLevels[i]);
            }

            var distinct = result.Distinct().ToList();
            return distinct.Except(usedShapes).ToList();
        }

        private void StartNewQuestion()
        {
            if (usedShapes.Count == shapeLevels.SelectMany(l => l).Distinct().Count())
            {
                PlaySound("успех.wav");
                ShowResult();
                return;
            }

            labelPointsDelta.Text = $"Точки: {score}";
            labelPointsDelta.ForeColor = Color.Black;
            labelPointsDelta.Visible = true;

            pnlResults.Visible = false;
            pnlGame.Visible = true;
            lblFeedback.Visible = true;
            btnOption1.Visible = true;
            btnOption2.Visible = true;
            btnOption3.Visible = true;
            btnBack.Visible = true;
            pictureBox1.Visible = true;
            lblDifficulty.Visible = true;

            SetOptionsEnabled(true);

            lblFeedback.Text = "";
            lblDifficulty.Text = $"Ниво: {currentDifficulty}";
            hasLostPointsThisLevel = false;

            var availableShapes = GetAvailableShapes();

            if (availableShapes.Count == 0)
            {
                PlaySound("успех.wav");
                ShowResult();
                return;
            }

            correctShape = availableShapes[rand.Next(availableShapes.Count)];
            usedShapes.Add(correctShape);
            shapeBrush = GetRandomBrush();

            var pool = shapeLevels.SelectMany(x => x).Distinct().Except(new[] { correctShape }).ToList();
            var wrong1 = pool[rand.Next(pool.Count)];
            pool.Remove(wrong1);
            var wrong2 = pool[rand.Next(pool.Count)];

            var options = new List<string> { correctShape, wrong1, wrong2 };
            options = options.OrderBy(x => rand.Next()).ToList();

            btnOption1.Text = options[0];
            btnOption2.Text = options[1];
            btnOption3.Text = options[2];
            pictureBox1.Invalidate();

            if (levelTimer != null) levelTimer.Stop();
            levelTimer = new Timer();
            levelTimer.Interval = 60000;
            levelTimer.Tick += (s, e) =>
            {
                levelTimer.Stop();
                PlaySound("ново ниво форма 2.wav");
                StartNewQuestion();
            };
            levelTimer.Start();
        }

        private Brush GetRandomBrush()
        {
            List<Brush> brushes = new List<Brush>
            {
                Brushes.Red, Brushes.Green, Brushes.Blue, Brushes.Yellow,
                Brushes.Orange, Brushes.Purple, Brushes.Pink, Brushes.Turquoise,
                Brushes.Brown, Brushes.Gold
            };
            return brushes[rand.Next(brushes.Count)];
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush brush = shapeBrush;

            switch (correctShape)
            {
                case "Кръг":
                    g.FillEllipse(brush, 50, 30, 100, 100); break;
                case "Квадрат":
                    g.FillRectangle(brush, 50, 30, 100, 100); break;
                case "Триъгълник":
                    g.FillPolygon(brush, new Point[] { new Point(100, 30), new Point(50, 130), new Point(150, 130) }); break;
                case "Сърце":
                    g.FillEllipse(brush, 60, 30, 40, 40);
                    g.FillEllipse(brush, 100, 30, 40, 40);
                    g.FillPolygon(brush, new Point[] { new Point(60, 60), new Point(140, 60), new Point(100, 130) }); break;
                case "Звезда":
                    g.FillPolygon(brush, new Point[] {
                        new Point(100, 30), new Point(110, 65), new Point(150, 65),
                        new Point(115, 90), new Point(125, 130), new Point(100, 105),
                        new Point(75, 130), new Point(85, 90), new Point(50, 65), new Point(90, 65)
                    }); break;
                case "Правоъгълник":
                    g.FillRectangle(brush, 50, 50, 120, 80); break;
                case "Овал":
                    g.FillEllipse(brush, 50, 50, 120, 80); break;
                case "Ромб":
                    g.FillPolygon(brush, new Point[] {
                        new Point(100, 30), new Point(150, 80),
                        new Point(100, 130), new Point(50, 80)
                    }); break;
                case "Кръст":
                    g.FillRectangle(brush, 90, 40, 20, 80);
                    g.FillRectangle(brush, 60, 70, 80, 20); break;
                case "Петоъгълник":
                    g.FillPolygon(brush, new Point[] {
                        new Point(100, 30), new Point(150, 70),
                        new Point(125, 130), new Point(75, 130), new Point(50, 70)
                    }); break;
                case "Шестоъгълник":
                    g.FillPolygon(brush, new Point[] {
                        new Point(80, 30), new Point(120, 30),
                        new Point(150, 80), new Point(120, 130),
                        new Point(80, 130), new Point(50, 80)
                    }); break;
                default:
                    g.DrawString("?", new Font("Arial", 24), Brushes.Black, 90, 70); break;
            }
        }

        private void CheckAnswer(string selected)
        {
            levelTimer.Stop();
            SetOptionsEnabled(false);
            int delta = 0;

            if (selected == correctShape && delta <= 10)
            {
                lblFeedback.Text = "✅ Правилно!";
                lblFeedback.ForeColor = Color.Green;
                PlaySound("верен отговор.wav");
                delta = +10;
                score += delta;
                currentDifficulty++;

                labelPointsDelta.Text = $"+{delta} точки";
                labelPointsDelta.ForeColor = Color.Green;

                Timer delay = new Timer();
                delay.Interval = 1500;
                delay.Tick += (s, e) =>
                {
                    delay.Stop();
                    labelPointsDelta.Text = $"Точки: {score}";
                    labelPointsDelta.ForeColor = Color.Black;

                    Timer nextDelay = new Timer();
                    nextDelay.Interval = 1500;
                    nextDelay.Tick += (s2, e2) =>
                    {
                        nextDelay.Stop();
                        StartNewQuestion();
                    };
                    nextDelay.Start();
                };
                delay.Start();
            }
            else
            {
                lblFeedback.Text = "❌ Грешно!";
                lblFeedback.ForeColor = Color.Red;
                PlaySound("грешен отговор.wav");

                if (!hasLostPointsThisLevel)
                {
                    delta = -10;
                    score = Math.Max(0, score + delta);
                    hasLostPointsThisLevel = true;

                    labelPointsDelta.Text = $"{delta} точки";
                    labelPointsDelta.ForeColor = Color.Red;
                }

                if (!difficultyErrors.ContainsKey(currentDifficulty))
                    difficultyErrors[currentDifficulty] = 1;
                else
                    difficultyErrors[currentDifficulty]++;

                if (difficultyErrors[currentDifficulty] >= 3)
                {
                    var result = MessageBox.Show("Ти сбърка 3 пъти. Искаш ли да рестартираш играта?", "Грешка", MessageBoxButtons.RetryCancel);
                    if (result == DialogResult.Retry)
                    {
                        currentDifficulty = 1;
                        score = 0;
                        usedShapes.Clear();
                        difficultyErrors.Clear();
                        StartNewQuestion();
                    }
                    else this.Close();
                    return;
                }

                Timer delay = new Timer();
                delay.Interval = 1500;
                delay.Tick += (s, e) =>
                {
                    delay.Stop();
                    labelPointsDelta.Text = $"Точки: {score}";
                    labelPointsDelta.ForeColor = Color.Black;

                    Timer nextDelay = new Timer();
                    nextDelay.Interval = 1500;
                    nextDelay.Tick += (s2, e2) =>
                    {
                        nextDelay.Stop();
                        StartNewQuestion();
                    };
                    nextDelay.Start();
                };
                delay.Start();
            }
        }

        private void ShowResult()
        {
            previousScoreLabel.Text = $"Предишни точки: {previousScore}";
            currentScoreLabel.Text = $"Текущи точки: {score}";
            previousScore = score;

            pnlGame.Visible = false;
            pnlResults.Visible = true;
        }

        private void btnOption1_Click(object sender, EventArgs e) => CheckAnswer(btnOption1.Text);
        private void btnOption2_Click(object sender, EventArgs e) => CheckAnswer(btnOption2.Text);
        private void btnOption3_Click(object sender, EventArgs e) => CheckAnswer(btnOption3.Text);
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void btnRestart_Click(object sender, EventArgs e)
        {
            currentDifficulty = 1;
            score = 0;
            usedShapes.Clear();
            difficultyErrors.Clear();
            PlaySound("ново ниво форма 2.wav");
            StartNewQuestion();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Close();
        }
    }
}
