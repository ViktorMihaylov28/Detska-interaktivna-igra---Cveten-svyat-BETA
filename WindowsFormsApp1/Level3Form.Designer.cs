namespace Цветен_свят
{
    partial class Level3Form
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlGame;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.Label labelPointsDelta;
        private System.Windows.Forms.Button btnOption1;
        private System.Windows.Forms.Button btnOption2;
        private System.Windows.Forms.Button btnOption3;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label currentScoreLabel;
        private System.Windows.Forms.Label previousScoreLabel;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlGame = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.labelPointsDelta = new System.Windows.Forms.Label();
            this.btnOption1 = new System.Windows.Forms.Button();
            this.btnOption2 = new System.Windows.Forms.Button();
            this.btnOption3 = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.previousScoreLabel = new System.Windows.Forms.Label();
            this.currentScoreLabel = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlGame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGame
            // 
            this.pnlGame.Controls.Add(this.pictureBox1);
            this.pnlGame.Controls.Add(this.lblFeedback);
            this.pnlGame.Controls.Add(this.lblDifficulty);
            this.pnlGame.Controls.Add(this.labelPointsDelta);
            this.pnlGame.Controls.Add(this.btnOption1);
            this.pnlGame.Controls.Add(this.btnOption2);
            this.pnlGame.Controls.Add(this.btnOption3);
            this.pnlGame.Controls.Add(this.btnBack);
            this.pnlGame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGame.Location = new System.Drawing.Point(0, 0);
            this.pnlGame.Name = "pnlGame";
            this.pnlGame.Size = new System.Drawing.Size(461, 450);
            this.pnlGame.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(140, 55);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblFeedback
            // 
            this.lblFeedback.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFeedback.Location = new System.Drawing.Point(12, 406);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(160, 25);
            this.lblFeedback.TabIndex = 1;
            this.lblFeedback.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFeedback.Click += new System.EventHandler(this.lblFeedback_Click);
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.Location = new System.Drawing.Point(20, 20);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(100, 20);
            this.lblDifficulty.TabIndex = 2;
            // 
            // labelPointsDelta
            // 
            this.labelPointsDelta.Location = new System.Drawing.Point(425, 36);
            this.labelPointsDelta.Name = "labelPointsDelta";
            this.labelPointsDelta.Size = new System.Drawing.Size(150, 20);
            this.labelPointsDelta.TabIndex = 3;
            // 
            // btnOption1
            // 
            this.btnOption1.Location = new System.Drawing.Point(170, 236);
            this.btnOption1.Name = "btnOption1";
            this.btnOption1.Size = new System.Drawing.Size(120, 40);
            this.btnOption1.TabIndex = 4;
            this.btnOption1.Click += new System.EventHandler(this.btnOption1_Click);
            // 
            // btnOption2
            // 
            this.btnOption2.Location = new System.Drawing.Point(170, 282);
            this.btnOption2.Name = "btnOption2";
            this.btnOption2.Size = new System.Drawing.Size(120, 40);
            this.btnOption2.TabIndex = 5;
            this.btnOption2.Click += new System.EventHandler(this.btnOption2_Click);
            // 
            // btnOption3
            // 
            this.btnOption3.Location = new System.Drawing.Point(170, 328);
            this.btnOption3.Name = "btnOption3";
            this.btnOption3.Size = new System.Drawing.Size(120, 40);
            this.btnOption3.TabIndex = 6;
            this.btnOption3.Click += new System.EventHandler(this.btnOption3_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(360, 409);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlResults
            // 
            this.pnlResults.Controls.Add(this.previousScoreLabel);
            this.pnlResults.Controls.Add(this.currentScoreLabel);
            this.pnlResults.Controls.Add(this.btnRestart);
            this.pnlResults.Controls.Add(this.btnExit);
            this.pnlResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResults.Location = new System.Drawing.Point(0, 0);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(461, 450);
            this.pnlResults.TabIndex = 1;
            this.pnlResults.Visible = false;
            // 
            // previousScoreLabel
            // 
            this.previousScoreLabel.Location = new System.Drawing.Point(200, 120);
            this.previousScoreLabel.Name = "previousScoreLabel";
            this.previousScoreLabel.Size = new System.Drawing.Size(200, 25);
            this.previousScoreLabel.TabIndex = 0;
            // 
            // currentScoreLabel
            // 
            this.currentScoreLabel.Location = new System.Drawing.Point(200, 150);
            this.currentScoreLabel.Name = "currentScoreLabel";
            this.currentScoreLabel.Size = new System.Drawing.Size(200, 25);
            this.currentScoreLabel.TabIndex = 1;
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new System.Drawing.Point(200, 200);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(90, 30);
            this.btnRestart.TabIndex = 2;
            this.btnRestart.Text = "Рестарт";
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(310, 200);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 30);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Изход";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Level3Form
            // 
            this.ClientSize = new System.Drawing.Size(461, 450);
            this.Controls.Add(this.pnlGame);
            this.Controls.Add(this.pnlResults);
            this.Name = "Level3Form";
            this.Text = "Цветен свят - Ниво 3";
            this.Load += new System.EventHandler(this.Level3Form_Load);
            this.pnlGame.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlResults.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
