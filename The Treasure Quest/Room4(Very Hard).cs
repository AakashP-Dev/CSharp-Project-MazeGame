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
    public partial class R4 : Form
    {
        bool isInvincible = false;
        int CurrentLives;
        public R4(int LivesFromPrevious)
        {
            InitializeComponent();
            this.CurrentLives = LivesFromPrevious;
        }

        private void R4_Load(object sender, EventArgs e)
        {
            UpdateHeartUI();
        }

        private void UpdateHeartUI()
        {
            if (CurrentLives == 4)
            {
                heart5.Visible = false;
            }
            else if (CurrentLives == 3)
            {
                heart5.Visible = false;
                heart4.Visible = false;
            }
            else if (CurrentLives == 2)
            {
                heart5.Visible = false;
                heart4.Visible = false;
                heart3.Visible = false;
            }
            else if (CurrentLives == 1)
            {
                heart5.Visible = false;
                heart4.Visible = false;
                heart3.Visible = false;
                heart2.Visible = false;
            }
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
            CurrentLives--;
            if (CurrentLives == 4) heart5.Visible = false;
            else if (CurrentLives == 3) heart4.Visible = false;
            else if (CurrentLives == 2) heart3.Visible = false;
            else if (CurrentLives == 1) heart2.Visible = false;
            else if (CurrentLives == 0)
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

                        MessageBox.Show("Congragulations you have Found the Treasure and Completed the Quest! Thanks for Playing.");
                        Home_Page home = new Home_Page();
                        home.Show();
                        this.Close();

                        break;
                    }
                }
            }
        }

        private void R4_KeyDown(object sender, KeyEventArgs e)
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
                if (!isInvincible)
                {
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
            Player.BackColor = Color.Transparent;
            InvincibleTimer.Stop();
        }
    }
}