using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Treasure_Quest
{
    public partial class R1 : Form
    {
        bool isInvincible = false;
        int lives = 5;

        public R1()
        {
            InitializeComponent();
        }

        private void R1_Load(object sender, EventArgs e)
        {

        }

        private bool isTouchingWall()
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "Wall")
                {
                    if (Player.Bounds.IntersectsWith(x.Bounds))
                    {
                        return true;
                    }
                }

            }
            return false;
        }

        private void LoseLife()
        {
            lives--;
            if (lives == 4) heart5.Visible = false;
            else if (lives == 3) heart4.Visible = false;
            else if (lives == 2) heart3.Visible = false;
            else if (lives == 1) heart2.Visible = false;
            else if (lives == 0)
            {
                heart1.Visible = false;
                GameOver();
            }
        }

        private void GameOver()
        {
            this.KeyPreview = false;

            MessageBox.Show("The Dungeon has claimed another soul... GAME OVER.");
            Home_Page home = new Home_Page();
            home.Show();
            this.Close();
        }

        private void CheckForWin()
        {
            foreach (Control x in this.Controls)
            {
                // Look for the item tagged "goal"
                if (x is PictureBox && (string)x.Tag == "YouWon")
                {
                    if (Player.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.KeyPreview = false;

                        MessageBox.Show("Room 1 Complete! Onward to the next challenge.");
                        R2 level2 = new R2(this.lives);
                        level2.Show();
                        this.Hide();

                        break;
                    }
                }
            }
        }

        private void R1_KeyDown(object sender, KeyEventArgs e)
        {
            int speed = 5;
            int x = Player.Left;
            int y = Player.Top;

            if (e.KeyCode == Keys.Up) Player.Top -= speed;
            if (e.KeyCode == Keys.Down) Player.Top += speed;
            if (e.KeyCode == Keys.Left) Player.Left -= speed;
            if (e.KeyCode == Keys.Right) Player.Left += speed;

            if (isTouchingWall())
            {
                Player.Location = new Point(x, y);
                if (!isInvincible) {
                    LoseLife();
                    isInvincible = true;
                    Player.BackColor = Color.Red;
                    InvincibleTimer.Start();
                }
            }
            CheckForWin();
        }

        private void InvincibleTimer_Tick(object sender, EventArgs e)
        {
            isInvincible = false;
            Player.BackColor = Color.Transparent; // Back to normal
            InvincibleTimer.Stop();
        }
    }
}
