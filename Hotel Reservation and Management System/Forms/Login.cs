using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System
{
    public partial class frmLogin : Form
    {
        private readonly IUserRepository _userRepository = RepositoryFactory.CreateUserRepository();
        private readonly IRoomRepository _roomRepository = RepositoryFactory.CreateRoomRepository();
        private readonly IRateRepository _rateRepository = RepositoryFactory.CreateRateRepository();

        private Label lblNavHome = null!;
        private Label lblNavRooms = null!;
        private Label lblNavLogin = null!;

        private Panel pnlHomeOverview = null!;
        private Panel pnlRoomsOverview = null!;
        private DataGridView dgvPublicRooms = null!;
        private ComboBox cmbPublicRoomFilter = null!;
        private CheckBox chkAvailableOnly = null!;
        private bool isPasswordVisible = false;

        public frmLogin()
        {
            InitializeComponent();

            pnlTitle.BackColor = Color.FromArgb(40, 255, 255, 255);
            RoundControl(pnlTitle, 30);
            RoundControl(btnLogin, 18);

            BuildTopNavigation();
            BuildHomeOverviewPanel();
            BuildRoomsOverviewPanel();

            SwitchView("Login"); // Default to Login card so staff can sign in immediately
            frmLogin_Resize(null, null);
            this.ActiveControl = null;
        }

        private void BuildTopNavigation()
        {
            lblNavHome = CreateNavLabel("Home");
            lblNavRooms = CreateNavLabel("Rooms");
            lblNavLogin = CreateNavLabel("Login");

            lblNavHome.Click += (s, e) => SwitchView("Home");
            lblNavRooms.Click += (s, e) => SwitchView("Rooms");
            lblNavLogin.Click += (s, e) => SwitchView("Login");

            this.Controls.Add(lblNavHome);
            this.Controls.Add(lblNavRooms);
            this.Controls.Add(lblNavLogin);
        }

        private Label CreateNavLabel(string text)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lbl.MouseEnter += (s, e) => lbl.ForeColor = Color.FromArgb(166, 191, 212);
            lbl.MouseLeave += (s, e) => lbl.ForeColor = Color.White;
            return lbl;
        }

        private void SwitchView(string view)
        {
            pnlHomeOverview.Visible = view == "Home";
            pnlRoomsOverview.Visible = view == "Rooms";
            pnlTitle.Visible = view == "Login";

            lblNavHome.Font = new Font("Segoe UI", 12F, view == "Home" ? FontStyle.Bold | FontStyle.Underline : FontStyle.Regular);
            lblNavRooms.Font = new Font("Segoe UI", 12F, view == "Rooms" ? FontStyle.Bold | FontStyle.Underline : FontStyle.Regular);
            lblNavLogin.Font = new Font("Segoe UI", 12F, view == "Login" ? FontStyle.Bold | FontStyle.Underline : FontStyle.Regular);

            if (view == "Rooms") LoadPublicRooms();
        }

        private void BuildHomeOverviewPanel()
        {
            pnlHomeOverview = new Panel
            {
                Width = 560,
                Height = 360,
                BackColor = Color.FromArgb(40, 255, 255, 255),
                Visible = false
            };

            var lblWelcome = new Label
            {
                Text = "WELCOME TO STAYSYNC",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(500, 40),
                Location = new Point(30, 35)
            };

            var lblSub = new Label
            {
                Text = "Seamless reservations, fast front-desk check-in,\nand transparent billing for every guest stay.",
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(230, 240, 255),
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(480, 55),
                Location = new Point(40, 82)
            };

            var lblHighlights = new Label
            {
                Text = "5 Room Tiers   •   Real-Time Availability   •   24/7 Front Desk",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(50, 15, 23, 42),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(460, 42),
                Location = new Point(50, 160)
            };

            var btnExplore = new Button
            {
                Text = "Explore Rooms",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(14, 116, 214),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(185, 44),
                Location = new Point(80, 240)
            };
            btnExplore.FlatAppearance.BorderSize = 0;
            btnExplore.Click += (s, e) => SwitchView("Rooms");

            var btnStaffLogin = new Button
            {
                Text = "Staff Login",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(185, 44),
                Location = new Point(295, 240)
            };
            btnStaffLogin.FlatAppearance.BorderSize = 0;
            btnStaffLogin.Click += (s, e) => SwitchView("Login");

            pnlHomeOverview.Controls.Add(lblWelcome);
            pnlHomeOverview.Controls.Add(lblSub);
            pnlHomeOverview.Controls.Add(lblHighlights);
            pnlHomeOverview.Controls.Add(btnExplore);
            pnlHomeOverview.Controls.Add(btnStaffLogin);

            this.Controls.Add(pnlHomeOverview);
            RoundControl(pnlHomeOverview, 30);
            RoundControl(lblHighlights, 14);
            RoundControl(btnExplore, 18);
            RoundControl(btnStaffLogin, 18);
        }

        private void BuildRoomsOverviewPanel()
        {
            pnlRoomsOverview = new Panel
            {
                Width = 780,
                Height = 430,
                BackColor = Color.FromArgb(40, 255, 255, 255),
                Visible = false
            };

            var lblHeader = new Label
            {
                Text = "Rooms & Nightly Rates",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 22)
            };

            cmbPublicRoomFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Width = 175,
                Location = new Point(28, 62)
            };
            cmbPublicRoomFilter.Items.Add("All Room Types");
            cmbPublicRoomFilter.SelectedIndex = 0;
            cmbPublicRoomFilter.SelectedIndexChanged += (s, e) => LoadPublicRooms();

            chkAvailableOnly = new CheckBox
            {
                Text = "Available Only",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(220, 65)
            };
            chkAvailableOnly.CheckedChanged += (s, e) => LoadPublicRooms();

            var btnGoLogin = new Button
            {
                Text = "Staff Login",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(14, 116, 214),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(130, 32),
                Location = new Point(620, 58)
            };
            btnGoLogin.FlatAppearance.BorderSize = 0;
            btnGoLogin.Click += (s, e) => SwitchView("Login");

            dgvPublicRooms = new DataGridView
            {
                Location = new Point(28, 105),
                Size = new Size(722, 295),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                ScrollBars = ScrollBars.Both,
                BackgroundColor = Color.FromArgb(15, 23, 42),
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false
            };

            dgvPublicRooms.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvPublicRooms.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPublicRooms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvPublicRooms.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvPublicRooms.ColumnHeadersHeight = 36;

            dgvPublicRooms.DefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dgvPublicRooms.DefaultCellStyle.ForeColor = Color.White;
            dgvPublicRooms.DefaultCellStyle.SelectionBackColor = Color.FromArgb(14, 116, 214);
            dgvPublicRooms.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvPublicRooms.RowTemplate.Height = 32;

            dgvPublicRooms.Columns.Add("RoomNo", "Room #");
            dgvPublicRooms.Columns.Add("RoomType", "Room Type");
            dgvPublicRooms.Columns.Add("Capacity", "Max Guests");
            dgvPublicRooms.Columns.Add("Rate", "Rate / Night");
            dgvPublicRooms.Columns.Add("Status", "Status");
            dgvPublicRooms.Columns.Add("Description", "Highlights");

            pnlRoomsOverview.Controls.Add(lblHeader);
            pnlRoomsOverview.Controls.Add(cmbPublicRoomFilter);
            pnlRoomsOverview.Controls.Add(chkAvailableOnly);
            pnlRoomsOverview.Controls.Add(btnGoLogin);
            pnlRoomsOverview.Controls.Add(dgvPublicRooms);

            this.Controls.Add(pnlRoomsOverview);
            RoundControl(pnlRoomsOverview, 28);
            RoundControl(btnGoLogin, 14);
        }

        private void LoadPublicRooms()
        {
            try
            {
                var rooms = _roomRepository.GetAllRooms();
                var plans = _rateRepository.GetRatePlans();
                DateTime today = DateTime.Today;

                if (cmbPublicRoomFilter.Items.Count <= 1)
                {
                    foreach (var t in rooms.Select(r => r.RoomType).Distinct().OrderBy(t => t))
                        cmbPublicRoomFilter.Items.Add(t);
                }

                string selectedType = cmbPublicRoomFilter.SelectedItem?.ToString() ?? "All Room Types";
                bool onlyAvail = chkAvailableOnly.Checked;

                var filtered = rooms.Where(r =>
                    (selectedType == "All Room Types" || r.RoomType == selectedType) &&
                    (!onlyAvail || r.Status == RoomStatus.Available));

                dgvPublicRooms.Rows.Clear();
                foreach (var r in filtered)
                {
                    var activePlan = plans
                        .Where(p => p.Status == RateStatus.Active &&
                                    string.Equals(p.RoomType, r.RoomType, StringComparison.OrdinalIgnoreCase) &&
                                    today >= p.EffectiveFrom.Date &&
                                    today <= p.EffectiveTo.Date)
                        .OrderBy(p => string.Equals(p.Season, "Regular", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                        .ThenByDescending(p => p.RateId)
                        .FirstOrDefault();

                    string rateDisplay = activePlan != null
                        ? $"₱{RateRepository.GetNightlyRate(activePlan, today):N2}"
                        : "N/A";

                    dgvPublicRooms.Rows.Add(
                        r.RoomNumber,
                        r.RoomType,
                        $"{r.MaxOccupancy} pax",
                        rateDisplay,
                        r.Status.ToString(),
                        r.Description ?? "Standard amenities included");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load room overview.\n\n" + ex.Message);
            }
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

        private void frmLogin_Resize(object? sender, EventArgs? e)
        {
            // Position Top-Right Navigation (Home | Rooms | Login)
            if (lblNavLogin != null)
            {
                int rightMargin = 45;
                int topY = 38;
                lblNavLogin.Location = new Point(this.ClientSize.Width - rightMargin - lblNavLogin.Width, topY);
                lblNavRooms.Location = new Point(lblNavLogin.Left - 32 - lblNavRooms.Width, topY);
                lblNavHome.Location = new Point(lblNavRooms.Left - 32 - lblNavHome.Width, topY);
            }

            // Center Login Card
            pnlTitle.Left = (this.ClientSize.Width - pnlTitle.Width) / 2;
            pnlTitle.Top = Math.Max(120, (this.ClientSize.Height - pnlTitle.Height) / 2 + 30);

            // Center Home Hero Card
            if (pnlHomeOverview != null)
            {
                pnlHomeOverview.Left = (this.ClientSize.Width - pnlHomeOverview.Width) / 2;
                pnlHomeOverview.Top = Math.Max(120, (this.ClientSize.Height - pnlHomeOverview.Height) / 2 + 30);
            }

            // Center Rooms Overview Card
            if (pnlRoomsOverview != null)
            {
                pnlRoomsOverview.Left = (this.ClientSize.Width - pnlRoomsOverview.Width) / 2;
                pnlRoomsOverview.Top = Math.Max(110, (this.ClientSize.Height - pnlRoomsOverview.Height) / 2 + 30);
            }
        }

        private void lblEye_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Enter Password") return;
            isPasswordVisible = !isPasswordVisible;
            txtPassword.UseSystemPasswordChar = !isPasswordVisible;
            lblEye.ForeColor = isPasswordVisible ? Color.FromArgb(78, 84, 224) : Color.Gray;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() => { this.ActiveControl = null; }));
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string? selectedRole = cmbRole.SelectedItem?.ToString()?.Trim();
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

            Form nextForm = selectedRole switch
            {
                "Super Admin" => new Manager_Dashboard(),
                "Front Desk" => new Receptionist_Dashboard(),
                _ => throw new InvalidOperationException("Unknown role selected.")
            };

            nextForm.FormClosed += (s, args) =>
            {
                txtUsername.Clear();
                txtPassword.Clear();
                cmbRole.SelectedIndex = -1;
                SwitchView("Login");
                this.Show();
            };
            nextForm.Show();
            this.Hide();
        }

        // Preserve existing Designer event stubs
        private void label1_Click(object sender, EventArgs e) { }
        private void lblHome_MouseEnter(object sender, EventArgs e) { }
        private void lblHome_MouseLeave(object sender, EventArgs e) { }
        private void frmLogin_Shown(object sender, EventArgs e) { }
        private void txtUsername_Enter(object sender, EventArgs e) { }
        private void txtUsername_Leave(object sender, EventArgs e) { }
        private void txtPassword_Enter(object sender, EventArgs e) { }
        private void txtPassword_Leave(object sender, EventArgs e) { }
        private void lblLogin_Click(object sender, EventArgs e) { }
        private void frmLogin_Load(object sender, EventArgs e) { }
        private void frmLogin_Load_1(object sender, EventArgs e) { }
        private void lblTagline_Click(object sender, EventArgs e) { }
    }
}
