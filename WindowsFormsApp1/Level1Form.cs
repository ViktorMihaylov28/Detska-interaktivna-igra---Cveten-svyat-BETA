using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace Цветен_свят
{
    public partial class Level1Form : Form
    {
        // Възпроизвежда аудио файл от директорията "Resources"
        private void PlaySound(string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "Resources", fileName);
            if (File.Exists(path))
            {
                SoundPlayer player = new SoundPlayer(path);
                player.Play();
            }
        }

        // Речник със съответствие между цветово име и Color стойност
        private Dictionary<string, Color> colorOptions = new Dictionary<string, Color>()
        {
            {"Червен", Color.Red }, {"Зелен", Color.Green }, {"Син", Color.Blue }, {"Жълт", Color.Yellow },
            {"Оранжев", Color.Orange }, {"Лилав", Color.Purple }, {"Розов", Color.Pink }, {"Кафяв", Color.Brown },
            {"Тюркоаз", Color.Turquoise }, {"Сив", Color.Gray }, {"Бял", Color.White }, {"Черен", Color.Black },
            {"Златист", Color.Gold }, {"Сребрист", Color.Silver }, {"Лимонен", Color.LemonChiffon }, {"Лайм", Color.Lime },
            {"Индиго", Color.Indigo }, {"Ментов", Color.MediumAquamarine }, {"Слонова кост", Color.Ivory }, {"Бежов", Color.Beige }
        };

        private string correctColor; // Правилният отговор за текущия въпрос
        private Random rand = new Random(); // Генератор на случайни стойности
        private int currentDifficulty = 1; // Текуща трудност (от 1 до 10)
        private int maxDifficulty = 10; // Максимална трудност
        private Timer levelTimer; // Таймер за всяко ниво
        private string lastColor = null; // Последният използван цвят
        private List<string> usedColors = new List<string>(); // Използвани цветове за да няма повторения
        private int score = 0; // Текущи точки
        private int previousScore = 0; // Предишни точки (за сравнение след края)
        private Dictionary<int, int> difficultyErrors = new Dictionary<int, int>(); // Грешки на всяка трудност
        private bool hasLostPointsThisLevel = false; // Флаг дали вече е отнети точки за текущо ниво

        public Level1Form()
        {
            InitializeComponent();
            PlaySound("ново ниво.wav");
        }

        // Зарежда първия въпрос при стартиране на формата
        private void Level1Form_Load(object sender, EventArgs e)
        {
            StartNewQuestion();
        }

        // Активира или деактивира бутоните с възможности за избор
        private void SetOptionsEnabled(bool enabled)
        {
            btnOption1.Enabled = enabled;
            btnOption2.Enabled = enabled;
            btnOption3.Enabled = enabled;
        }

        // Генерира нов въпрос с произволен цвят и 3 възможности
        private void StartNewQuestion()
        {
            // Актуализира визуално текущите точки
            labelPointsDelta.Text = $"Точки: {score}";
            labelPointsDelta.ForeColor = Color.Black;
            labelPointsDelta.Visible = true;

            // Показва панела с въпросите, скрива финалния екран
            pnlResults.Visible = false;
            pnlGame.Visible = true;
            lblFeedback.Visible = true;
            btnOption1.Visible = true;
            btnOption2.Visible = true;
            btnOption3.Visible = true;
            btnBack.Visible = true;
            colorPanel.Visible = true;
            lblDifficulty.Visible = true;

            SetOptionsEnabled(true);

            lblFeedback.Text = "";
            lblDifficulty.Text = $"Ниво: {currentDifficulty}";
            hasLostPointsThisLevel = false;

            // Избира цветове, които още не са използвани
            var availableColors = colorOptions.Keys
                .Where(c => !usedColors.Contains(c))
                .Take(Math.Min(currentDifficulty * 2, colorOptions.Count))
                .ToList();

            // Рестартира списъка ако са изчерпани
            if (availableColors.Count < 3)
            {
                usedColors.Clear();
                availableColors = colorOptions.Keys.Take(Math.Min(currentDifficulty * 2, colorOptions.Count)).ToList();
            }

            // Избира правилния отговор, различен от последния
            do
            {
                correctColor = availableColors[rand.Next(availableColors.Count)];
            } while (correctColor == lastColor && availableColors.Count > 1);

            lastColor = correctColor;
            usedColors.Add(correctColor);

            // Разбъркване на 3 опции, включително правилната
            var shuffled = new List<string>(availableColors);
            while (shuffled.Count < 3)
            {
                var extra = colorOptions.Keys.Except(shuffled).ToList();
                shuffled.Add(extra[rand.Next(extra.Count)]);
            }

            shuffled = shuffled.OrderBy(x => rand.Next()).Take(3).ToList();
            if (!shuffled.Contains(correctColor)) shuffled[0] = correctColor;
            shuffled = shuffled.OrderBy(x => rand.Next()).ToList();

            // Задаване на текста на бутоните и цвета на панела
            btnOption1.Text = shuffled[0];
            btnOption2.Text = shuffled[1];
            btnOption3.Text = shuffled[2];
            colorPanel.BackColor = colorOptions[correctColor];

            // Стартиране на таймера за автоматичен преход след 60 секунди
            if (levelTimer != null) levelTimer.Stop();
            levelTimer = new Timer();
            levelTimer.Interval = 60000;
            levelTimer.Tick += (s, e) =>
            {
                levelTimer.Stop();
                PlaySound("ново ниво.wav");
                StartNewQuestion();
            };
            levelTimer.Start();
        }

        // Проверява избрания отговор и дава точки или грешка
        private void CheckAnswer(string selected)
        {
            levelTimer.Stop();
            SetOptionsEnabled(false);
            int delta = 0;

            if (selected == correctColor)
            {
                lblFeedback.Text = "✅ Правилно!";
                lblFeedback.ForeColor = Color.Green;
                PlaySound("верен отговор.wav");

                delta = +10;
                score += delta;
                currentDifficulty++;

                labelPointsDelta.Text = $"+{delta} точки";
                labelPointsDelta.ForeColor = Color.Green;

                // Изчакване преди следващ въпрос или финал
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
                        if (currentDifficulty > maxDifficulty)
                        {
                            PlaySound("успех.wav");
                            ShowResult();
                        }
                        else
                        {
                            PlaySound("ново ниво.wav");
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
                    score += delta;
                    hasLostPointsThisLevel = true;

                    labelPointsDelta.Text = $"{delta} точки";
                    labelPointsDelta.ForeColor = Color.Red;
                }
                else
                {
                    labelPointsDelta.Text = $"Точки: {score}";
                    labelPointsDelta.ForeColor = Color.Black;
                }

                // Брояч на грешки за всяка трудност
                if (!difficultyErrors.ContainsKey(currentDifficulty))
                    difficultyErrors[currentDifficulty] = 1;
                else
                    difficultyErrors[currentDifficulty]++;

                // При 3 грешки показва избор за рестарт или изход
                if (difficultyErrors[currentDifficulty] >= 3)
                {
                    var result = MessageBox.Show("Ти сбурка 3 пъти. Искаш ли да рестартираш играта?", "Грешка", MessageBoxButtons.RetryCancel);
                    if (result == DialogResult.Retry)
                    {
                        currentDifficulty = 1;
                        score = 0;
                        difficultyErrors.Clear();
                        PlaySound("ново ниво.wav");
                        StartNewQuestion();
                    }
                    else
                    {
                        this.Close();
                    }
                    return;
                }

                // Изчакване преди нов въпрос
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

        // Показва резултатите в края на нивото
        private void ShowResult()
        {
            previousScoreLabel.Text = $"Предишни точки: {previousScore}";
            currentScoreLabel.Text = $"Текущи точки: {score}";
            previousScore = score;

            pnlGame.Visible = false;
            pnlResults.Visible = true;
        }

        // Събития за клик на бутоните
        private void btnOption1_Click(object sender, EventArgs e) => CheckAnswer(btnOption1.Text);
        private void btnOption2_Click(object sender, EventArgs e) => CheckAnswer(btnOption2.Text);
        private void btnOption3_Click(object sender, EventArgs e) => CheckAnswer(btnOption3.Text);

        // Затваря текущата форма
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        // Рестартира нивото и трудността
        private void btnRestart_Click(object sender, EventArgs e)
        {
            currentDifficulty = 1;
            score = 0;
            difficultyErrors.Clear();
            PlaySound("ново ниво.wav");
            StartNewQuestion();
        }

        // Затваря формата и показва главното меню
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Close();
        }

        private void pnlGame_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
