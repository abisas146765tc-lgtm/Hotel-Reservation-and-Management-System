using Hotel_Reservation_and_Management_System;
using Hotel_Reservation_and_Management_System.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Interface;

namespace Hotel_Reservation_and_Management_System
{
    public partial class frmLogin : Form
    {
        private readonly IUserRepository _userRepository = RepositoryFactory.CreateUserRepository();

        public frmLogin()
        {
            InitializeComponent();
            pnlTitle.BackColor = Color.FromArgb(40, 255, 255, 255);
            RoundControl(pnlTitle, 30);
            frmLogin_Resize(null, null);

            this.ActiveControl = null;
            RoundControl(btnLogin, 18);
        }

        private void RoundControl(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            control.Region = new Region(path);
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void lblHome_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.ForeColor = Color.FromArgb(166, 191, 212);
            }
        }

        private void lblHome_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.ForeColor = Color.White;
            }
        }


        private void frmLogin_Resize(object sender, EventArgs e)
        {
            pnlTitle.Left = (this.ClientSize.Width - pnlTitle.Width) / 2;
            int centerY = (this.ClientSize.Height - pnlTitle.Height) / 2 + 30;
            pnlTitle.Top = Math.Max(120, centerY); // Never overlaps the STAYSYNC header
        }

        private void frmLogin_Shown(object sender, EventArgs e)
        {

        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {

        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {

        }

        bool isPasswordVisible = false;
        private void lblEye_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Enter Password") return;

            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                txtPassword.UseSystemPasswordChar = false;
                lblEye.ForeColor = Color.FromArgb(78, 84, 224);
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                lblEye.ForeColor = Color.Gray;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {

        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {

        }

        private void lblLogin_Click(object sender, EventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() => { this.ActiveControl = null; }));
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void lblTagline_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string selectedRole = cmbRole.SelectedItem?.ToString().Trim();

            if (string.IsNullOrEmpty(selectedRole))
            {
                MessageBox.Show("Please select a role.", "No Role Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || username == "Enter Username" ||
           string.IsNullOrWhiteSpace(password) || password == "Enter Password")

            {
                MessageBox.Show("Please enter both username and password.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _userRepository.Authenticate(username, password);
            if (user == null || user.Role != selectedRole)

            {
                MessageBox.Show("Invalid credentials or role selection.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form nextForm = null;

            switch (selectedRole)
            {
                case "Super Admin":
                    nextForm = new Manager_Dashboard();
                    break;

                case "Front Desk":
                    nextForm = new Receptionist_Dashboard();
                    break;

                default:
                    MessageBox.Show("Unknown role selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            nextForm.FormClosed += (s, args) =>
            {
                txtUsername.Clear();
                txtPassword.Clear();
                cmbRole.SelectedIndex = -1;
                this.Show();
            };
            nextForm.Show();
            this.Hide();
        }

        private void frmLogin_Load_1(object sender, EventArgs e)
        {

        }
    }

}
