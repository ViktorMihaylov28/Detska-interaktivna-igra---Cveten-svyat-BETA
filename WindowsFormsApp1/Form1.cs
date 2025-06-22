using System;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace Цветен_свят
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void btnLevel1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Level1Form level1 = new Level1Form();
            level1.Owner = this; // ➕ задаваме owner
            level1.FormClosed += (s, args) => this.Show();
            level1.Show();
        }


        private void btnLevel2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Level2Form level2 = new Level2Form();
            level2.FormClosed += (s, args) => this.Show();
            level2.Show();
        }
        private void btnLevel3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Level3Form level3 = new Level3Form();
            level3.FormClosed += (s, args) => this.Show();
            level3.Show();
        }
    }
}
