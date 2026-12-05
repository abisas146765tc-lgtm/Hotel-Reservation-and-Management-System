using System;
using System.Drawing;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;


namespace Hotel_Reservation_and_Management_System
{
    public partial class RoomManagement : Form
    {
        private readonly IRoomRepository _roomRepository;
        public RoomManagement()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _roomRepository = RepositoryFactory.CreateRoomRepository();

            LoadRooms();
        }

        private void RoomManagement_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadRooms()
        {
            dgvRooms.DataSource = null;
            dgvRooms.DataSource = _roomRepository.GetAllRooms();
        }
    }
}
