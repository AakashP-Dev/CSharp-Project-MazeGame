using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Configuration;

namespace The_Treasure_Quest
{
    public partial class Home_Page : Form
    {
        public Home_Page()
        {
            InitializeComponent();
        }

        private void Home_Page_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void EnterBtn_Click_(object sender, EventArgs e)
        {
            LoginForm LoginPage = new LoginForm();
            LoginPage.Show();
            this.Hide();
        }
        private void btnEnter_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.ShowDialog();
        }
        private void btnAlreadyPlayed_Click(object sender, EventArgs e)
        {
            PlayerListForm plf = new PlayerListForm();
            plf.Show();
            this.Hide();
        }

    }
}
