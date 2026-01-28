using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Xml.Linq;


namespace The_Treasure_Quest
{
    public partial class PlayerListForm : Form
    {
        public PlayerListForm()
        {
            InitializeComponent();
        }

        private void PlayerListForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(
                        ConfigurationManager.ConnectionStrings["MazeDB"].ConnectionString))
                {
                    string query = "SELECT PlayerName FROM Players";
                    SqlCommand cmd = new SqlCommand(query, con);

                    con.Open();  
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lstPlayers.Items.Add(dr["PlayerName"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void btnSelect_Click(object sender, EventArgs e)
        {
            PasswordForm Password = new PasswordForm();
            Password.Show();
            this.Hide();
        }

        private void lstPlayers_DoubleClick(object sender, EventArgs e)
        {
            if (lstPlayers.SelectedItem == null)
            {
                MessageBox.Show("Please select a player");
                return;
            }

            string selectedPlayer = lstPlayers.SelectedItem.ToString();

            PasswordForm pf = new PasswordForm(selectedPlayer);
            pf.Show();
            this.Hide();
        }
    }
}
