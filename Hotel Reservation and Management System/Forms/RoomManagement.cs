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
        private int selectedRoomId = 0; // to keep track of the room being edited or deleted
        public RoomManagement()
        {
            InitializeComponent();

            ConfigureRoomGrid(); //displays the room data in a grid format with columns for
                                 //Room Number, Room Type, Status, Capacity, and Description

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _roomRepository = RepositoryFactory.CreateRoomRepository(); // calls RepositoryFactory because the roomManagement
                                                                        // needs something to manage rooms

            LoadRooms(); //Load rooms from the database and display them in the DataGridView
        }

        private void RoomManagement_Load(object sender, EventArgs e) //loads the form and initializes the
                                                                     //controls when the form is first displayed
        {
            LoadRooms();
            ClearForm(); 
        }

        private void btnSave_Click(object sender, EventArgs e) // Add Room
        {
            //Makes sure the user filled in the boxes
            if (txtRoomNumber.Text.Trim() == "" || cmbRoomType.Text == "" || cmbStatus.Text == "")//.trim() removes whitespace
            {
                MessageBox.Show("Please fill in Room Number, Room Type, and Status.");
                return;   // stop here, don't save
            }
            else
            {
                Room room = new Room(); // Calls the Room class to create a new room object
                room.RoomNumber = txtRoomNumber.Text.Trim(); // assign the room number to the room object
                room.RoomType = cmbRoomType.Text; //Assign the room type to the room object
                room.Status = Enum.Parse<RoomStatus>(cmbStatus.Text); //Assign the room status to the room object
                room.MaxOccupancy = (int)nudCapacity.Value; //Assign the room capacity to the room object
                room.Description = txtDescription.Text.Trim(); //Assign the room description to the room object

                try
                {
                    if (selectedRoomId == 0)
                    { // if selectedRoomId is 0, it means we are adding a new room

                        _roomRepository.AddRoom(room); // Calls addRoom from RoomRepo to add room to the database
                        MessageBox.Show("Room Added Successfully!"); // Show a message box to the user
                    }
                    else
                    {
                        room.RoomId = selectedRoomId; // if selectedRoomId is not 0, it means we are updating an existing room
                        _roomRepository.UpdateRoom(room); // Calls updateRoom from RoomRepo to update the room in the database
                        MessageBox.Show("Room Updated Successfully!"); // Show a message box to the user
                    }

                    ClearForm(); // Clear the form after adding the room
                    LoadRooms(); // Reload the rooms to show the new room in the grid
                }
                catch
                {
                    MessageBox.Show("Could not save. That room number may already exist.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(selectedRoomId== 0)
            {// if selectedRoomId is 0, it means no room is selected
                MessageBox.Show("Please select a room in the list first.");
                return;
            }
            else
            {
                // Ask the user for confirmation before deleting the room
                DialogResult answer = MessageBox.Show("Are you sure to delete this room?", "Confirm", MessageBoxButtons.YesNo);
                // If the user clicks Yes, delete the room
                if (answer == DialogResult.Yes)
                {
                    _roomRepository.DeleteRoom(selectedRoomId); // Calls deleteRoom from RoomRepo to delete the room from the database
                    MessageBox.Show("Room Deleted Successfully!"); // Show a message box to the user
                    ClearForm(); // Clear the form after deleting the room
                    LoadRooms(); // Reload the rooms to show the updated list in the grid
                }
                else
                {
                    return; // If the user clicks No, go back to the form without deleting the room
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm(); // Clear the form when the user clicks the Clear button
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // the user clicked the header row, ignore it
            else 
            { 
                // Get the Room that belongs to the clicked row
                Room room = (Room)dgvRooms.Rows[e.RowIndex].DataBoundItem;

                selectedRoomId = room.RoomId;          // remember which room we are editing 
                txtRoomNumber.Text = room.RoomNumber; 
                cmbRoomType.SelectedItem = room.RoomType;
                cmbStatus.SelectedItem = room.Status.ToString();
                nudCapacity.Value = room.MaxOccupancy;
                txtDescription.Text = room.Description;
                btnSave.Text = "Update Room";      // button now says Update
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRooms(); //Reload the rooms to show the updated list in the grid
        }

        private void LoadRooms() //declare a method to load rooms from the database and display them in the DataGridView
        {
            string keyword = txtSearch.Text.Trim(); //get the search keyword from the search text box
            if (keyword == "")
            {
                dgvRooms.DataSource = _roomRepository.GetAllRooms(); // fetches current collection of rooms from
                                                                     // the database and displays them in the DataGridView
            }
            else
            {
                dgvRooms.DataSource = _roomRepository.Search(keyword); // fetches current collection of rooms from
                                                                       // the database that match the search keyword and displays them in the DataGridView  
            }
        }


        private void ConfigureRoomGrid()    
        {
            dgvRooms.AutoGenerateColumns = false;

            //nameof() is used to get the name of the property as a string, which is useful for data binding
            colRoomNumber.DataPropertyName = nameof(Room.RoomNumber); //read the value from the RoomNumber property of each room 
            colRoomType.DataPropertyName = nameof(Room.RoomType); //read the value from the RoomType property of each room  
            colStatus.DataPropertyName = nameof(Room.Status);
            colCapacity.DataPropertyName = nameof(Room.MaxOccupancy);
            colDescription.DataPropertyName = nameof(Room.Description);
        }

        private void ClearForm() // clears the form after a room is added or edited
        {
            selectedRoomId = 0; //clears the selected room id so that the next time the user clicks on a room, it will be treated as a new room
            txtRoomNumber.Clear(); // clears the room number text box
            cmbRoomType.SelectedIndex = -1;// clears the room type combo box
            cmbStatus.SelectedItem = "Available"; // sets the status combo box to "Available" by default
            nudCapacity.Value = 1; // sets the capacity numeric up down to 1 by default
            txtDescription.Clear(); // clears the description text box
            btnSave.Text = "Add Room";// sets the button text to "Add Room" by default
        }

    }
}
