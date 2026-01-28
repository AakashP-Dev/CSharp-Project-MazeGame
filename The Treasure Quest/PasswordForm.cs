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
using System.Xml.Linq;
using System.Configuration;

namespace The_Treasure_Quest
{
    public partial class PasswordForm : Form
    {
        private string playerName;

        public PasswordForm()
        {
            InitializeComponent();
        }
        public PasswordForm(string name)
        {
            InitializeComponent();
            playerName = name;
            lblPlayer.Text = name;
        }

        private void PasswordForm_Load(object sender, EventArgs e)
        {
        }
    
    private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con =
               new SqlConnection(ConfigurationManager
                   .ConnectionStrings["MazeDB"].ConnectionString))
            {
                string query =
                    "SELECT COUNT(*) FROM Players WHERE PlayerName=@n AND Password=@p";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@n", playerName);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                con.Open();
                int result = (int)cmd.ExecuteScalar();

                if (result == 1)
                {
                    MessageBox.Show("Login Successful!");
                    this.Hide();
                    new MazeGameForm.Show();
                    R1 level1 = new R1();
                    level1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong Password!");
                }
            }
        }
    }

}

internal class MazeGameForm
{
    public MazeGameForm()
    {
    }

    internal class Show
    {
        public Show()
        {
        }
    }
}

