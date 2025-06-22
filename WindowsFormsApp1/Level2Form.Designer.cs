using System.Windows.Forms;
using System.Drawing;

namespace Цветен_свят
{
    partial class Level2Form
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblFeedback, lblDifficulty, currentScoreLabel, previousScoreLabel, label1, labelPointsDelta;
        private Button btnOption1, btnOption2, btnOption3, btnBack, btnRestart, btnExit;
        private PictureBox pictureBox1;
        private Panel pnlGame, pnlResults;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFeedback = new System.Windows.Forms.Label();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.btnOption1 = new System.Windows.Forms.Button();
            this.btnOption2 = new System.Windows.Forms.Button();
            this.btnOption3 = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlGame = new System.Windows.Forms.Panel();
            this.labelPointsDelta = new System.Windows.Forms.Label();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.currentScoreLabel = new System.Windows.Forms.Label();
            this.previousScoreLabel = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlGame.SuspendLayout();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFeedback
            // 
            this.lblFeedback.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFeedback.Location = new System.Drawing.Point(12, 416);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(200, 30);
            this.lblFeedback.TabIndex = 5;
            this.lblFeedback.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDifficulty.Location = new System.Drawing.Point(10, 9);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(150, 25);
            this.lblDifficulty.TabIndex = 0;
            // 
            // btnOption1
            // 
            this.btnOption1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOption1.Location = new System.Drawing.Point(103, 220);
            this.btnOption1.Name = "btnOption1";
            this.btnOption1.Size = new System.Drawing.Size(158, 33);
            this.btnOption1.TabIndex = 2;
            this.btnOption1.Click += new System.EventHandler(this.btnOption1_Click);
            // 
            // btnOption2
            // 
            this.btnOption2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOption2.Location = new System.Drawing.Point(103, 263);
            this.btnOption2.Name = "btnOption2";
            this.btnOption2.Size = new System.Drawing.Size(158, 33);
            this.btnOption2.TabIndex = 3;
            this.btnOption2.Click += new System.EventHandler(this.btnOption2_Click);
            // 
            // btnOption3
            // 
            this.btnOption3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOption3.Location = new System.Drawing.Point(103, 306);
            this.btnOption3.Name = "btnOption3";
            this.btnOption3.Size = new System.Drawing.Size(158, 33);
            this.btnOption3.TabIndex = 4;
            this.btnOption3.Click += new System.EventHandler(this.btnOption3_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(280, 418);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(80, 30);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(76, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(214, 156);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // pnlGame
            // 
            this.pnlGame.BackColor = System.Drawing.Color.White;
            this.pnlGame.Controls.Add(this.lblDifficulty);
            this.pnlGame.Controls.Add(this.labelPointsDelta);
            this.pnlGame.Controls.Add(this.pictureBox1);
            this.pnlGame.Controls.Add(this.btnOption1);
            this.pnlGame.Controls.Add(this.btnOption2);
            this.pnlGame.Controls.Add(this.btnOption3);
            this.pnlGame.Controls.Add(this.lblFeedback);
            this.pnlGame.Controls.Add(this.btnBack);
            this.pnlGame.Location = new System.Drawing.Point(0, 0);
            this.pnlGame.Name = "pnlGame";
            this.pnlGame.Size = new System.Drawing.Size(372, 460);
            this.pnlGame.TabIndex = 0;
            // 
            // labelPointsDelta
            // 
            this.labelPointsDelta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelPointsDelta.Location = new System.Drawing.Point(240, 9);
            this.labelPointsDelta.Name = "labelPointsDelta";
            this.labelPointsDelta.Size = new System.Drawing.Size(120, 25);
            this.labelPointsDelta.TabIndex = 7;
            this.labelPointsDelta.Text = "Точки: 0";
            this.labelPointsDelta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlResults
            // 
            this.pnlResults.BackColor = System.Drawing.Color.LightBlue;
            this.pnlResults.Controls.Add(this.currentScoreLabel);
            this.pnlResults.Controls.Add(this.previousScoreLabel);
            this.pnlResults.Controls.Add(this.btnRestart);
            this.pnlResults.Controls.Add(this.btnExit);
            this.pnlResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResults.Location = new System.Drawing.Point(0, 0);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(372, 460);
            this.pnlResults.TabIndex = 1;
            this.pnlResults.Visible = false;
            // 
            // currentScoreLabel
            // 
            this.currentScoreLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.currentScoreLabel.Location = new System.Drawing.Point(50, 80);
            this.currentScoreLabel.Name = "currentScoreLabel";
            this.currentScoreLabel.Size = new System.Drawing.Size(220, 30);
            this.currentScoreLabel.TabIndex = 0;
            this.currentScoreLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // previousScoreLabel
            // 
            this.previousScoreLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.previousScoreLabel.Location = new System.Drawing.Point(50, 120);
            this.previousScoreLabel.Name = "previousScoreLabel";
            this.previousScoreLabel.Size = new System.Drawing.Size(220, 25);
            this.previousScoreLabel.TabIndex = 1;
            this.previousScoreLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(50, 200);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(100, 30);
            this.btnRestart.TabIndex = 2;
            this.btnRestart.Text = "Рестарт";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(170, 200);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 30);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Изход";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 2;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Visible = false;
            // 
            // Level2Form
            // 
            this.ClientSize = new System.Drawing.Size(372, 460);
            this.Controls.Add(this.pnlGame);
            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.label1);
            this.Name = "Level2Form";
            this.Text = "Ниво 2: Светът на фигурите";
            this.Load += new System.EventHandler(this.Level2Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlGame.ResumeLayout(false);
            this.pnlResults.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
