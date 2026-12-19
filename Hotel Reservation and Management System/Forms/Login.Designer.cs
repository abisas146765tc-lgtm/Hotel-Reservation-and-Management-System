namespace Hotel_Reservation_and_Management_System
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            lblNameLogin = new Label();
            lblTagline = new Label();
            pnlTitle = new Panel();
            btnLogin = new Button();
            pnlRoleBox = new Panel();
            cmbRole = new ComboBox();
            pnlPassword = new Panel();
            lblEye = new Label();
            txtPassword = new TextBox();
            pnlUsername = new Panel();
            txtUsername = new TextBox();
            lblLoginInpnl = new Label();
            pnlTitle.SuspendLayout();
            pnlRoleBox.SuspendLayout();
            pnlPassword.SuspendLayout();
            pnlUsername.SuspendLayout();
            SuspendLayout();
            // 
            // lblNameLogin
            // 
            lblNameLogin.AutoSize = true;
            lblNameLogin.BackColor = Color.Transparent;
            lblNameLogin.Font = new Font("Showcard Gothic", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNameLogin.ForeColor = Color.White;
            lblNameLogin.Location = new Point(44, 42);
            lblNameLogin.Margin = new Padding(4, 0, 4, 0);
            lblNameLogin.Name = "lblNameLogin";
            lblNameLogin.Size = new Size(248, 54);
            lblNameLogin.TabIndex = 0;
            lblNameLogin.Text = "StaySync";
            lblNameLogin.Click += label1_Click;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.BackColor = Color.Transparent;
            lblTagline.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTagline.ForeColor = Color.White;
            lblTagline.Location = new Point(55, 96);
            lblTagline.Name = "lblTagline";
            lblTagline.RightToLeft = RightToLeft.Yes;
            lblTagline.Size = new Size(529, 29);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Seamless reservations, smarter hotel operations";
            lblTagline.TextAlign = ContentAlignment.TopCenter;
            lblTagline.Click += lblTagline_Click;
            // 
            // pnlTitle
            // 
            pnlTitle.Anchor = AnchorStyles.None;
            pnlTitle.Controls.Add(btnLogin);
            pnlTitle.Controls.Add(pnlRoleBox);
            pnlTitle.Controls.Add(pnlPassword);
            pnlTitle.Controls.Add(pnlUsername);
            pnlTitle.Controls.Add(lblLoginInpnl);
            pnlTitle.Cursor = Cursors.Hand;
            pnlTitle.Location = new Point(573, 233);
            pnlTitle.Margin = new Padding(4, 5, 4, 5);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(461, 502);
            pnlTitle.TabIndex = 6;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.HotTrack;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Microsoft Sans Serif", 11F);
            btnLogin.ForeColor = SystemColors.ButtonFace;
            btnLogin.Location = new Point(74, 330);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(299, 55);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pnlRoleBox
            // 
            pnlRoleBox.BackColor = Color.Transparent;
            pnlRoleBox.Controls.Add(cmbRole);
            pnlRoleBox.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlRoleBox.ForeColor = SystemColors.GrayText;
            pnlRoleBox.Location = new Point(74, 232);
            pnlRoleBox.Name = "pnlRoleBox";
            pnlRoleBox.Size = new Size(300, 62);
            pnlRoleBox.TabIndex = 1;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.ForeColor = SystemColors.GrayText;
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Super Admin", "Front Desk" });
            cmbRole.Location = new Point(4, 15);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(293, 30);
            cmbRole.TabIndex = 0;
            cmbRole.TabStop = false;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.Transparent;
            pnlPassword.Controls.Add(lblEye);
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlPassword.ForeColor = SystemColors.GrayText;
            pnlPassword.Location = new Point(74, 163);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(300, 62);
            pnlPassword.TabIndex = 2;
            // 
            // lblEye
            // 
            lblEye.AutoSize = true;
            lblEye.BackColor = Color.White;
            lblEye.Cursor = Cursors.Hand;
            lblEye.Font = new Font("Segoe UI Symbol", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEye.Location = new Point(267, 20);
            lblEye.Name = "lblEye";
            lblEye.Size = new Size(30, 25);
            lblEye.TabIndex = 1;
            lblEye.Text = "👁";
            lblEye.Click += lblEye_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(3, 20);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter Password";
            txtPassword.Size = new Size(294, 28);
            txtPassword.TabIndex = 0;
            txtPassword.TabStop = false;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Enter += txtPassword_Enter;
            txtPassword.Leave += txtPassword_Leave;
            // 
            // pnlUsername
            // 
            pnlUsername.BackColor = Color.Transparent;
            pnlUsername.Controls.Add(txtUsername);
            pnlUsername.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlUsername.ForeColor = SystemColors.GrayText;
            pnlUsername.Location = new Point(74, 97);
            pnlUsername.Name = "pnlUsername";
            pnlUsername.Size = new Size(300, 62);
            pnlUsername.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.ForeColor = SystemColors.WindowText;
            txtUsername.Location = new Point(3, 15);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter Username";
            txtUsername.Size = new Size(294, 28);
            txtUsername.TabIndex = 0;
            txtUsername.TabStop = false;
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // lblLoginInpnl
            // 
            lblLoginInpnl.Anchor = AnchorStyles.None;
            lblLoginInpnl.AutoSize = true;
            lblLoginInpnl.BackColor = Color.Transparent;
            lblLoginInpnl.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginInpnl.ForeColor = SystemColors.Control;
            lblLoginInpnl.Location = new Point(185, 38);
            lblLoginInpnl.Margin = new Padding(4, 0, 4, 0);
            lblLoginInpnl.Name = "lblLoginInpnl";
            lblLoginInpnl.Size = new Size(87, 30);
            lblLoginInpnl.TabIndex = 0;
            lblLoginInpnl.Text = "LOGIN";
            // 
            // frmLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1370, 661);
            Controls.Add(pnlTitle);
            Controls.Add(lblTagline);
            Controls.Add(lblNameLogin);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1000, 700);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            WindowState = FormWindowState.Maximized;
            Load += frmLogin_Load_1;
            Shown += frmLogin_Shown;
            Resize += frmLogin_Resize;
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            pnlRoleBox.ResumeLayout(false);
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            pnlUsername.ResumeLayout(false);
            pnlUsername.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNameLogin;
        private Label lblTagline;
        private Panel pnlTitle;
        private Label lblLoginpnl;
        private Label lblLoginInpnl;
        private Panel pnlUsername;
        private TextBox txtUsername;
        private Panel pnlPassword;
        private TextBox txtPassword;
        private Label lblEye;
        private Panel pnlRoleBox;
        private Button btnLogin;
        private ComboBox cmbRole;
    }
}