using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace The_Treasure_Quest
{
    public partial class Home_Page : Form
    {
        String connString = @"Data Source=AAKASH-LOQ-LAPT\SQLEXPRESS; Initial Catalog=MazeDB; Integrated Security=True;";
        public Home_Page()
        {
            InitializeComponent();
        }

        private void Home_Page_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void BtnNewPlayer_Click(object sender, EventArgs e)
        {
            pnlNewPlayer.Visible = true;
        }

        private void BtnAlreadyPlayed_Click(object sender, EventArgs e)
        {
            pnlAlreadyPlayed.Visible = true;
            LoadPlayerNames();
        }

        private void LoadPlayerNames()
        {
            playerList.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT PlayerName FROM Players";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        playerList.Items.Add(reader["PlayerName"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading players: " + ex.Message);
                }
            }
        }

        private void BtnLoginAP_Click(object sender, EventArgs e)
        {
            if (playerList.SelectedItem == null)
            {
                MessageBox.Show("Please select a player name from the list.");
                return;
            }

            string selectedUser = playerList.SelectedItem.ToString();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM Players WHERE PlayerName = @user AND Password = @pass";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", selectedUser);
                        cmd.Parameters.AddWithValue("@pass", txtPassword_AP.Text);

                        int UserExists = (int)cmd.ExecuteScalar();

                        if (UserExists > 0)
                        {
                            GameData.CurrentLives = 5;
                            GameData.CurrentPlayerName = selectedUser;
                            pnlAlreadyPlayed.Visible = false;
                            btnEnter.Visible = true;
                            btnShowHistory.Visible = true;
                        }
                        else
                        {
                            MessageBox.Show("Incorrect Password!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Failed: " + ex.Message);
                }
            }
        }

        private void BtnLogin_NP_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string checkUser = "SELECT COUNT(*) FROM Players WHERE PlayerName = @user";
                    SqlCommand checkCmd = new SqlCommand(checkUser, conn);
                    checkCmd.Parameters.AddWithValue("@user", txtPlayerName_NP.Text);

                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("This name is already taken! Choose another or use Already Played.");
                    }
                    else
                    {

                        string insertUser = "INSERT INTO Players (PlayerName, Password) VALUES (@user, @pass)";
                        SqlCommand insertCmd = new SqlCommand(insertUser, conn);
                        insertCmd.Parameters.AddWithValue("@user", txtPlayerName_NP.Text);
                        insertCmd.Parameters.AddWithValue("@pass", txtPassword_NP.Text);

                        insertCmd.ExecuteNonQuery();

                        MessageBox.Show("Name Registered Successful! Click Enter to start.");

                        GameData.CurrentPlayerName = txtPlayerName_NP.Text;
                        GameData.CurrentLives = 5;
                        pnlNewPlayer.Visible = false;
                        btnEnter.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Failed: " + ex.Message);
                }
            }
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            GameData.GameStartTime = DateTime.Now;
            R1 room1 = new R1();
            room1.Show();
            this.Hide();
        }

        private void BtnShowHistory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(GameData.CurrentPlayerName))
            {
                MessageBox.Show("Please login or register first to view your history!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT TOP 5 DateAndTimeOfPlaying, GameStatus, RoomReached, TimeTakenInSeconds " +
                                 "FROM GameHistory WHERE PlayerName = @name " +
                                 "ORDER BY DateAndTimeOfPlaying DESC";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", GameData.CurrentPlayerName); //

                    SqlDataReader reader = cmd.ExecuteReader();
                    string historyReport = $"--- Last 5 Quests for {GameData.CurrentPlayerName} ---\n\n";

                    bool hasData = false;
                    while (reader.Read())
                    {
                        hasData = true;
                        string date = Convert.ToDateTime(reader["DateAndTimeOfPlaying"]).ToShortDateString();
                        string status = reader["GameStatus"].ToString().Trim();
                        string room = reader["RoomReached"].ToString();
                        string time = reader["TimeTakenInSeconds"].ToString();

                        historyReport += $"[{date}] Status: {status} | Room: {room} | Time: {time}s\n";
                    }

                    if (hasData)
                    {
                        MessageBox.Show(historyReport, "Player Quest History");
                    }
                    else
                    {
                        MessageBox.Show("No quest history found. Go start your first adventure!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        private void BtnClose_NP_Click(object sender, EventArgs e)
        {
            pnlNewPlayer.Visible = false;
        }

        private void BtnClose_AP_Click(object sender, EventArgs e)
        {
            pnlAlreadyPlayed.Visible = false;
        }
    }
}