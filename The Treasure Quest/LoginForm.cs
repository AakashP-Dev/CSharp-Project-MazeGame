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

namespace The_Treasure_Quest
{
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            using (SqlConnection con =
                new SqlConnection(ConfigurationManager
                    .ConnectionStrings["MazeDB"].ConnectionString))
            {
                string query =
                    "INSERT INTO Players (PlayerName, Password) VALUES (@name, @pass)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Welcome to Treasure Quest!");
            this.Hide();
            new MazeGameForm.Show(); // your game form
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            R1 level1 = new R1();
            level1.Show();
            this.Hide();
        }

        private void btnAlreadyPlayed_Click_1(object sender, EventArgs e)
        {
            PlayerListForm list = new PlayerListForm();
            list.ShowDialog();
            PlayerListForm PlayerList = new PlayerListForm();
            PlayerList.Show();
            this.Hide();
        }
    }
}
