using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models.User;
using System.Linq;
using System;
using System.Drawing;
using System.Windows.Forms;


namespace Hotel_Reservation_and_Management_System
{
    public partial class UserManagement : Form
    {
        private readonly IUserRepository _userRepository;
        private int selectedUserId = 0;
        public UserManagement()
        {
            InitializeComponent();

            _userRepository = RepositoryFactory.CreateUserRepository();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            ConfigureUserGrid();

            LoadUsers();
        }

        private void UserManagement_Load(object sender, EventArgs e)
        {
            LoadUsers();
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // CHECK REQUIRED FIELDS
            if (txtUsername.Text.Trim() == "" ||
                txtFullName.Text.Trim() == "" ||
                cmbRole.Text == "" ||
                cmbUserStatus.Text == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            // CHECK FULL NAME
            string[] names = txtFullName.Text.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (names.Length < 2)
            {
                MessageBox.Show("Please enter at least a first and last name.");
                return;
            }

            // CHECK PASSWORD WHEN ADDING
            if (selectedUserId == 0)
            {
                if (txtPassword.Text == "" || txtConfirmPassword.Text == "")
                {
                    MessageBox.Show("Please enter and confirm the password.");
                    return;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }
            }
            else
            {
                // Password updating is not included in IUserRepository.Update()
                if (txtPassword.Text != "" || txtConfirmPassword.Text != "")
                {
                    MessageBox.Show("Password changes are not supported here.");
                    return;
                }
            }

            try
            {
                // CREATE USER OBJECT
                User user;

                if (cmbRole.Text == "Super Admin")
                    user = new Admin();
                else
                    user = new Receptionist();

                // ASSIGN USER INFORMATION
                user.Username = txtUsername.Text.Trim();

                user.FirstName = names[0];

                user.MiddleName = names.Length > 2
                    ? string.Join(" ", names.Skip(1).Take(names.Length - 2))
                    : null;

                user.LastName = names[names.Length - 1];

                user.Email = txtEmail.Text.Trim();

                user.Role = cmbRole.Text;

                user.IsActive = cmbUserStatus.Text == "Active";

                if (selectedUserId == 0)
                {
                    // GENERATE EMPLOYEE ID
                    user.EmployeeId = "EMP-" + user.Username;

                    _userRepository.Add(user, txtPassword.Text);

                    MessageBox.Show("User Added Successfully!");
                }
                else
                {
                    // UPDATE EXISTING USER
                    user.UserId = selectedUserId;

                    // RETAIN THE EXISTING EMPLOYEE ID
                    User? existingUser = _userRepository.GetById(selectedUserId);

                    if (existingUser == null)
                    {
                        MessageBox.Show("User not found.");
                        return;
                    }

                    user.EmployeeId = existingUser.EmployeeId;
                    user.Birthday = existingUser.Birthday;

                    _userRepository.Update(user);

                    MessageBox.Show("User Updated Successfully!");
                }

                ClearForm();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save user. " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to deactivate this user?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    _userRepository.Deactivate(selectedUserId);

                    MessageBox.Show("User Deactivated Successfully!");

                    ClearForm();
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not deactivate user. " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // GET THE USER FROM THE SELECTED ROW
            User user = (User)dgvUsers.Rows[e.RowIndex].DataBoundItem;

            selectedUserId = user.UserId;

            txtUserId.Text = user.UserId.ToString();
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            txtEmail.Text = user.Email ?? "";

            cmbRole.SelectedItem = user.Role;
            cmbUserStatus.SelectedItem = user.IsActive ? "Active" : "Inactive";

            // Password is not retrieved from the database
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            btnSave.Text = "Update User";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void ConfigureUserGrid()
        {
            dgvUsers.AutoGenerateColumns = false;

            colId.DataPropertyName = nameof(User.UserId);
            colUsername.DataPropertyName = nameof(User.Username);
            colFullName.DataPropertyName = nameof(User.FullName);
            colEmail.DataPropertyName = nameof(User.Email);
            colRole.DataPropertyName = nameof(User.Role);
            colStatus.DataPropertyName = nameof(User.IsActive);
        }

        private void LoadUsers()
        {
            string keyword = txtSearch.Text.Trim();

            if (keyword == "")
            {
                dgvUsers.DataSource = _userRepository.GetAllUsers();
            }
            else
            {
                dgvUsers.DataSource = _userRepository.Search(keyword);
            }
        }

        private void ClearForm()
        {
            selectedUserId = 0;

            txtUserId.Clear();
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();

            cmbRole.SelectedIndex = -1;
            cmbUserStatus.SelectedItem = "Active";

            txtPassword.Clear();
            txtConfirmPassword.Clear();

            btnSave.Text = "Add User";
        }


    }
}
