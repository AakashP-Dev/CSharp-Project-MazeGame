namespace The_Treasure_Quest
{
    partial class Home_Page
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnNewPlayer = new System.Windows.Forms.Button();
            this.btnAlreadyPlayed = new System.Windows.Forms.Button();
            this.btnShowHistory = new System.Windows.Forms.Button();
            this.txtPassword_AP = new System.Windows.Forms.TextBox();
            this.btnLogin_AP = new System.Windows.Forms.Button();
            this.pnlAlreadyPlayed = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.playerList = new System.Windows.Forms.ComboBox();
            this.BtnClose_AP = new System.Windows.Forms.Button();
            this.txtPlayerName_NP = new System.Windows.Forms.TextBox();
            this.pnlNewPlayer = new System.Windows.Forms.Panel();
            this.lblTimer = new System.Windows.Forms.Label();
            this.BtnClose_NP = new System.Windows.Forms.Button();
            this.btnLogin_NP = new System.Windows.Forms.Button();
            this.txtPassword_NP = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlAlreadyPlayed.SuspendLayout();
            this.pnlNewPlayer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.Game_Title;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(237, 40);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(421, 87);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnEnter
            // 
            this.btnEnter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEnter.BackColor = System.Drawing.Color.Transparent;
            this.btnEnter.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.btnEnter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEnter.Font = new System.Drawing.Font("Poor Richard", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnter.ForeColor = System.Drawing.Color.Khaki;
            this.btnEnter.Location = new System.Drawing.Point(341, 534);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(199, 89);
            this.btnEnter.TabIndex = 1;
            this.btnEnter.Text = "Enter";
            this.btnEnter.UseVisualStyleBackColor = false;
            this.btnEnter.Visible = false;
            this.btnEnter.Click += new System.EventHandler(this.BtnEnter_Click);
            // 
            // btnNewPlayer
            // 
            this.btnNewPlayer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNewPlayer.BackColor = System.Drawing.Color.Transparent;
            this.btnNewPlayer.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.btnNewPlayer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNewPlayer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNewPlayer.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewPlayer.ForeColor = System.Drawing.Color.Khaki;
            this.btnNewPlayer.Location = new System.Drawing.Point(76, 188);
            this.btnNewPlayer.Name = "btnNewPlayer";
            this.btnNewPlayer.Size = new System.Drawing.Size(199, 89);
            this.btnNewPlayer.TabIndex = 2;
            this.btnNewPlayer.Text = "New Player";
            this.btnNewPlayer.UseVisualStyleBackColor = false;
            this.btnNewPlayer.Click += new System.EventHandler(this.BtnNewPlayer_Click);
            // 
            // btnAlreadyPlayed
            // 
            this.btnAlreadyPlayed.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAlreadyPlayed.BackColor = System.Drawing.Color.Transparent;
            this.btnAlreadyPlayed.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.btnAlreadyPlayed.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAlreadyPlayed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAlreadyPlayed.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlreadyPlayed.ForeColor = System.Drawing.Color.Khaki;
            this.btnAlreadyPlayed.Location = new System.Drawing.Point(614, 188);
            this.btnAlreadyPlayed.Name = "btnAlreadyPlayed";
            this.btnAlreadyPlayed.Size = new System.Drawing.Size(199, 89);
            this.btnAlreadyPlayed.TabIndex = 3;
            this.btnAlreadyPlayed.Text = "Already played";
            this.btnAlreadyPlayed.UseVisualStyleBackColor = false;
            this.btnAlreadyPlayed.Click += new System.EventHandler(this.BtnAlreadyPlayed_Click);
            // 
            // btnShowHistory
            // 
            this.btnShowHistory.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnShowHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnShowHistory.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.btnShowHistory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnShowHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnShowHistory.Font = new System.Drawing.Font("Poor Richard", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowHistory.ForeColor = System.Drawing.Color.Khaki;
            this.btnShowHistory.Location = new System.Drawing.Point(341, 429);
            this.btnShowHistory.Name = "btnShowHistory";
            this.btnShowHistory.Size = new System.Drawing.Size(199, 89);
            this.btnShowHistory.TabIndex = 5;
            this.btnShowHistory.Text = "Show Player History";
            this.btnShowHistory.UseVisualStyleBackColor = false;
            this.btnShowHistory.Visible = false;
            this.btnShowHistory.Click += new System.EventHandler(this.BtnShowHistory_Click);
            // 
            // txtPassword_AP
            // 
            this.txtPassword_AP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword_AP.Location = new System.Drawing.Point(227, 197);
            this.txtPassword_AP.Name = "txtPassword_AP";
            this.txtPassword_AP.Size = new System.Drawing.Size(259, 22);
            this.txtPassword_AP.TabIndex = 2;
            // 
            // btnLogin_AP
            // 
            this.btnLogin_AP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogin_AP.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin_AP.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.btnLogin_AP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogin_AP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLogin_AP.Font = new System.Drawing.Font("Poor Richard", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin_AP.ForeColor = System.Drawing.Color.Khaki;
            this.btnLogin_AP.Location = new System.Drawing.Point(258, 262);
            this.btnLogin_AP.Name = "btnLogin_AP";
            this.btnLogin_AP.Size = new System.Drawing.Size(199, 89);
            this.btnLogin_AP.TabIndex = 6;
            this.btnLogin_AP.Text = "Login";
            this.btnLogin_AP.UseVisualStyleBackColor = false;
            this.btnLogin_AP.Click += new System.EventHandler(this.BtnLoginAP_Click);
            // 
            // pnlAlreadyPlayed
            // 
            this.pnlAlreadyPlayed.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlAlreadyPlayed.BackColor = System.Drawing.Color.Transparent;
            this.pnlAlreadyPlayed.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.Option_Board_bg;
            this.pnlAlreadyPlayed.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlAlreadyPlayed.Controls.Add(this.label1);
            this.pnlAlreadyPlayed.Controls.Add(this.playerList);
            this.pnlAlreadyPlayed.Controls.Add(this.btnLogin_AP);
            this.pnlAlreadyPlayed.Controls.Add(this.txtPassword_AP);
            this.pnlAlreadyPlayed.Controls.Add(this.BtnClose_AP);
            this.pnlAlreadyPlayed.Location = new System.Drawing.Point(76, 133);
            this.pnlAlreadyPlayed.Name = "pnlAlreadyPlayed";
            this.pnlAlreadyPlayed.Size = new System.Drawing.Size(737, 490);
            this.pnlAlreadyPlayed.TabIndex = 4;
            this.pnlAlreadyPlayed.Visible = false;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Goudy Old Style", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(249, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(221, 40);
            this.label1.TabIndex = 37;
            this.label1.Text = "Already Played";
            // 
            // playerList
            // 
            this.playerList.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.playerList.FormattingEnabled = true;
            this.playerList.Location = new System.Drawing.Point(227, 130);
            this.playerList.Name = "playerList";
            this.playerList.Size = new System.Drawing.Size(259, 24);
            this.playerList.TabIndex = 7;
            // 
            // BtnClose_AP
            // 
            this.BtnClose_AP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnClose_AP.BackColor = System.Drawing.Color.Transparent;
            this.BtnClose_AP.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.BtnClose_AP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnClose_AP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnClose_AP.Font = new System.Drawing.Font("Poor Richard", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClose_AP.ForeColor = System.Drawing.Color.Khaki;
            this.BtnClose_AP.Location = new System.Drawing.Point(258, 350);
            this.BtnClose_AP.Name = "BtnClose_AP";
            this.BtnClose_AP.Size = new System.Drawing.Size(199, 89);
            this.BtnClose_AP.TabIndex = 9;
            this.BtnClose_AP.Text = "Close";
            this.BtnClose_AP.UseVisualStyleBackColor = false;
            this.BtnClose_AP.Click += new System.EventHandler(this.BtnClose_AP_Click);
            // 
            // txtPlayerName_NP
            // 
            this.txtPlayerName_NP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPlayerName_NP.Location = new System.Drawing.Point(227, 122);
            this.txtPlayerName_NP.Name = "txtPlayerName_NP";
            this.txtPlayerName_NP.Size = new System.Drawing.Size(260, 22);
            this.txtPlayerName_NP.TabIndex = 6;
            // 
            // pnlNewPlayer
            // 
            this.pnlNewPlayer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlNewPlayer.BackColor = System.Drawing.Color.Transparent;
            this.pnlNewPlayer.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.Option_Board_bg;
            this.pnlNewPlayer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlNewPlayer.Controls.Add(this.lblTimer);
            this.pnlNewPlayer.Controls.Add(this.BtnClose_NP);
            this.pnlNewPlayer.Controls.Add(this.btnLogin_NP);
            this.pnlNewPlayer.Controls.Add(this.txtPlayerName_NP);
            this.pnlNewPlayer.Controls.Add(this.txtPassword_NP);
            this.pnlNewPlayer.Location = new System.Drawing.Point(76, 133);
            this.pnlNewPlayer.Name = "pnlNewPlayer";
            this.pnlNewPlayer.Size = new System.Drawing.Size(737, 478);
            this.pnlNewPlayer.TabIndex = 8;
            this.pnlNewPlayer.Visible = false;
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTimer.AutoSize = true;
            this.lblTimer.BackColor = System.Drawing.Color.Transparent;
            this.lblTimer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTimer.Font = new System.Drawing.Font("Goudy Old Style", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.Gold;
            this.lblTimer.Location = new System.Drawing.Point(274, 55);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(172, 40);
            this.lblTimer.TabIndex = 36;
            this.lblTimer.Text = "New Player";
            // 
            // BtnClose_NP
            // 
            this.BtnClose_NP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnClose_NP.BackColor = System.Drawing.Color.Transparent;
            this.BtnClose_NP.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.BtnClose_NP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnClose_NP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnClose_NP.Font = new System.Drawing.Font("Poor Richard", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClose_NP.ForeColor = System.Drawing.Color.Khaki;
            this.BtnClose_NP.Location = new System.Drawing.Point(265, 350);
            this.BtnClose_NP.Name = "BtnClose_NP";
            this.BtnClose_NP.Size = new System.Drawing.Size(199, 89);
            this.BtnClose_NP.TabIndex = 8;
            this.BtnClose_NP.Text = "Close";
            this.BtnClose_NP.UseVisualStyleBackColor = false;
            this.BtnClose_NP.Click += new System.EventHandler(this.BtnClose_NP_Click);
            // 
            // btnLogin_NP
            // 
            this.btnLogin_NP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogin_NP.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin_NP.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.button_bg;
            this.btnLogin_NP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogin_NP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLogin_NP.Font = new System.Drawing.Font("Poor Richard", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin_NP.ForeColor = System.Drawing.Color.Khaki;
            this.btnLogin_NP.Location = new System.Drawing.Point(265, 255);
            this.btnLogin_NP.Name = "btnLogin_NP";
            this.btnLogin_NP.Size = new System.Drawing.Size(199, 89);
            this.btnLogin_NP.TabIndex = 6;
            this.btnLogin_NP.Text = "Login";
            this.btnLogin_NP.UseVisualStyleBackColor = false;
            this.btnLogin_NP.Click += new System.EventHandler(this.BtnLogin_NP_Click);
            // 
            // txtPassword_NP
            // 
            this.txtPassword_NP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword_NP.Location = new System.Drawing.Point(227, 191);
            this.txtPassword_NP.Name = "txtPassword_NP";
            this.txtPassword_NP.Size = new System.Drawing.Size(259, 22);
            this.txtPassword_NP.TabIndex = 2;
            // 
            // Home_Page
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::The_Treasure_Quest.Properties.Resources.Main_Interface_BG;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(882, 653);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pnlNewPlayer);
            this.Controls.Add(this.pnlAlreadyPlayed);
            this.Controls.Add(this.btnNewPlayer);
            this.Controls.Add(this.btnEnter);
            this.Controls.Add(this.btnAlreadyPlayed);
            this.Controls.Add(this.btnShowHistory);
            this.Name = "Home_Page";
            this.Text = "Home_Page";
            this.Load += new System.EventHandler(this.Home_Page_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlAlreadyPlayed.ResumeLayout(false);
            this.pnlAlreadyPlayed.PerformLayout();
            this.pnlNewPlayer.ResumeLayout(false);
            this.pnlNewPlayer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnNewPlayer;
        private System.Windows.Forms.Button btnAlreadyPlayed;
        private System.Windows.Forms.Button btnShowHistory;
        private System.Windows.Forms.TextBox txtPassword_AP;
        private System.Windows.Forms.Button btnLogin_AP;
        private System.Windows.Forms.Panel pnlAlreadyPlayed;
        private System.Windows.Forms.ComboBox playerList;
        private System.Windows.Forms.TextBox txtPlayerName_NP;
        private System.Windows.Forms.Panel pnlNewPlayer;
        private System.Windows.Forms.Button btnLogin_NP;
        private System.Windows.Forms.TextBox txtPassword_NP;
        private System.Windows.Forms.Button BtnClose_NP;
        private System.Windows.Forms.Button BtnClose_AP;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label label1;
    }
}

