using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
        public R4()
        {
            InitializeComponent();
        }

        private void R4_Load(object sender, EventArgs e)
        {
            UpdateHeartUI();
        }

        private void UpdateHeartUI()
        {
            if (GameData.CurrentLives == 4)
            {
                heart5.Visible = false;
            }
            else if (GameData.CurrentLives == 3)
            {
                heart5.Visible = false;
                heart4.Visible = false;
            }
            else if (GameData.CurrentLives == 2)
            {
                heart5.Visible = false;
                heart4.Visible = false;
                heart3.Visible = false;
            }
            else if (GameData.CurrentLives == 1)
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
            GameData.CurrentLives--;
            if (GameData.CurrentLives == 4) heart5.Visible = false;
            else if (GameData.CurrentLives == 3) heart4.Visible = false;
            else if (GameData.CurrentLives == 2) heart3.Visible = false;
            else if (GameData.CurrentLives == 1) heart2.Visible = false;
            else if (GameData.CurrentLives == 0)
            {
                heart1.Visible = false;
                GameOver();
            }
        }

        private void GameOver()
        {
            this.KeyPreview = false;
            UpdatePlayerHistory("Lost", 4);
            MessageBox.Show("The Dungeon has claimed another soul... GAME OVER.");
            Home_Page home = new Home_Page();
            home.Show();
            this.Close();
        }

        private void CheckForWin()
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "YouWon")
                {
                    if (Player.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.KeyPreview = false;
                        GameData.GameEndTime = DateTime.Now;
                        int TotalSeconds = GameData.GetElapsedSeconds();
                        UpdatePlayerHistory("Won", 4);
                        MessageBox.Show($"Congragulations you have Found the Treasure and Completed the Quest within {TotalSeconds}!\nThanks for Playing.");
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

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTimer.Text = "Time: " + GameData.GetElapsedSeconds() + "s";
        }
        private void UpdatePlayerHistory(string status, int roomNum)
        {
            string connString = @"Data Source=AAKASH-LOQ-LAPT\SQLEXPRESS; Initial Catalog=MazeDB; Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = @"INSERT INTO GameHistory 
                          (PlayerName, DateAndTimeOfPlaying, TimeTakenInSeconds, GameStatus, RoomReached, HeartsAtEnd) 
                          VALUES (@name, GETDATE(), @time, @status, @room, @hearts)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", GameData.CurrentPlayerName);
                        cmd.Parameters.AddWithValue("@time", GameData.GetElapsedSeconds());
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@room", roomNum);
                        cmd.Parameters.AddWithValue("@hearts", GameData.CurrentLives);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("History Update Failed: " + ex.Message);
                }
            }
        }
    }
}