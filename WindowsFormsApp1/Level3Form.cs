using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace Цветен_свят
{
    public partial class Level3Form : Form
    {
        private string correctAnswer;
        private int currentDifficulty = 1;
        private int maxDifficulty = 10;
        private int score = 0;
        private int previousScore = 0;
        private Random rand = new Random();
        private Timer levelTimer;
        private bool hasLostPointsThisLevel = false;
        private Dictionary<int, int> difficultyErrors = new Dictionary<int, int>();
        private HashSet<string> usedAnimals = new HashSet<string>();

        private Dictionary<string, string> animalss = new Dictionary<string, string>
{
    { "Котка", @"Resources\котка.jpg" },
    { "Куче", @"Resources\куче.jpg" },
    { "Риба", @"Resources\риба.jpg" },
    { "Пингвин", @"Resources\пингвин.jpg" },
    { "Мече", @"Resources\мече.jpg" },
    { "Лисица", @"Resources\лисица.jpg" },
    { "Зайче", @"Resources\зайче.jpg" },
    { "Жираф", @"Resources\жираф.jpg" },
    { "Хипопотам", @"Resources\хипопотам.jpg" },
    { "Крокодил", @"Resources\крокодил.jpg" },
    { "Слон", @"Resources\слон.jpg" }
};


        public Level3Form()
        {
            InitializeComponent();
            PlaySound("ново ниво форма 3.wav");
        }

        private void Level3Form_Load(object sender, EventArgs e)
        {
            StartNewQuestion();
        }

        private void PlaySound(string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "Resources", fileName);
            if (File.Exists(path))
            {
                SoundPlayer player = new SoundPlayer(path);
                player.Play();
            }
        }

        private List<string> GetAvailableAnimals()
        {
            return animalss.Keys.Where(x => !usedAnimals.Contains(x)).ToList();
        }

        private void StartNewQuestion()
        {
            labelPointsDelta.Text = $"Точки: {score}";
            labelPointsDelta.ForeColor = Color.Black;
            labelPointsDelta.Visible = true;

            pnlResults.Visible = false;
            pnlGame.Visible = true;
            SetOptionsEnabled(true);
            lblFeedback.Text = "";
            lblDifficulty.Text = $"Ниво: {currentDifficulty}";
            hasLostPointsThisLevel = false;

            var available = GetAvailableAnimals();
            if (available.Count == 0)
            {
                usedAnimals.Clear();
                available = GetAvailableAnimals();
            }

            correctAnswer = available[rand.Next(available.Count)];
            usedAnimals.Add(correctAnswer);

            LoadImage(correctAnswer);

            List<string> options = new List<string>(animalss.Keys.Except(usedAnimals));
            options.Add(correctAnswer);

            while (options.Count < 3)
            {
                var extras = animalss.Keys.ToList();
                string next = extras[rand.Next(extras.Count)];
                if (!options.Contains(next)) options.Add(next);
            }

            options = options.OrderBy(x => rand.Next()).Take(3).ToList();
            if (!options.Contains(correctAnswer)) options[0] = correctAnswer;
            options = options.OrderBy(x => rand.Next()).ToList();

            btnOption1.Text = options[0];
            btnOption2.Text = options[1];
            btnOption3.Text = options[2];

            if (levelTimer != null) levelTimer.Stop();
            levelTimer = new Timer();
            levelTimer.Interval = 60000;
            levelTimer.Tick += delegate
            {
                levelTimer.Stop();
                PlaySound("ново ниво форма 3.wav");
                StartNewQuestion();
            };
            levelTimer.Start();
        }

        private void LoadImage(string name)
        {
            string path = Path.Combine(Application.StartupPath, animalss[name]);

            if (File.Exists(path))
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    pictureBox1.Image = Image.FromStream(fs);
                }

                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }


        private void SetOptionsEnabled(bool enabled)
        {
            btnOption1.Enabled = enabled;
            btnOption2.Enabled = enabled;
            btnOption3.Enabled = enabled;
        }

        private void CheckAnswer(string selected)
        {
            levelTimer.Stop();
            SetOptionsEnabled(false);
            int delta = 0;

            if (selected == correctAnswer)
            {
                lblFeedback.Text = "✅ Правилно!";
                lblFeedback.ForeColor = Color.Green;
                PlaySound("верен отговор.wav");
                delta = 10;
                score += delta;
                currentDifficulty++;

                labelPointsDelta.Text = $"+{delta} точки";
                labelPointsDelta.ForeColor = Color.Green;

                Timer delay = new Timer();
                delay.Interval = 1500;
                delay.Tick += delegate
                {
                    delay.Stop();
                    labelPointsDelta.Text = $"Точки: {score}";
                    labelPointsDelta.ForeColor = Color.Black;

                    Timer nextDelay = new Timer();
                    nextDelay.Interval = 1500;
                    nextDelay.Tick += delegate
                    {
                        nextDelay.Stop();
                        if (currentDifficulty > maxDifficulty)
                        {
                            PlaySound("успех.wav");
                            ShowResult();
                        }
                        else
                        {
                            PlaySound("ново ниво форма 3.wav");
                            StartNewQuestion();
                        }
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
                    var result = MessageBox.Show("3 грешки! Рестарт?", "Грешка", MessageBoxButtons.RetryCancel);
                    if (result == DialogResult.Retry)
                    {
                        currentDifficulty = 1;
                        score = 0;
                        difficultyErrors.Clear();
                        StartNewQuestion();
                    }
                    else this.Close();
                    return;
                }

                Timer delay = new Timer();
                delay.Interval = 1500;
                delay.Tick += delegate
                {
                    delay.Stop();
                    labelPointsDelta.Text = $"Точки: {score}";
                    labelPointsDelta.ForeColor = Color.Black;

                    Timer nextDelay = new Timer();
                    nextDelay.Interval = 1500;
                    nextDelay.Tick += delegate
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
            difficultyErrors.Clear();
            StartNewQuestion();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Close();
        }

        private void lblFeedback_Click(object sender, EventArgs e)
        {

        }
    }
}
