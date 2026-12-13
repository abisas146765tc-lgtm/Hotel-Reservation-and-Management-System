using System;
using System.Drawing;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class GuestRecords : Form
    {
        private readonly IGuestRepository _guestRepository;
        private int selectedGuestId = 0; // to keep track of the guest being edited or deleted
        public GuestRecords()
        {
            InitializeComponent();

            ConfigureGuestGrid(); //displays the guest data in a grid format with columns for
                                  //Name, Phone, Email, ID Number, and Classification

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _guestRepository = RepositoryFactory.CreateGuestRepository(); // calls RepositoryFactory because the GuestRecords
                                                                          // needs something to manage guests

            LoadGuests(); //Load guests from the database and display them in the DataGridView
        }

        private void GuestRecords_Load(object sender, EventArgs e)
        {
            LoadGuests(); //Load guests from the database and display them in the DataGridView
            ClearForm(); //Clears the form fields after saving the guest information
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "" || txtPhone.Text.Trim() == "" || txtEmail.Text.Trim() == "" || txtIdNumber.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return; // stop here, don't save
            }
            else
            {
                Guest guest = new Guest();
                guest.Name = txtFullName.Text.Trim();
                guest.Phone = txtPhone.Text.Trim();
                guest.Email = txtEmail.Text.Trim();
                guest.IdNumber = txtIdNumber.Text.Trim();
                guest.Classification = Enum.Parse<GuestClassification>(cmbClassification.Text);

                try 
                {
                    if (selectedGuestId == 0)
                    {// if selectedGuestId is 0, it means we are adding a new guest
                        _guestRepository.Add(guest); // Calls add from GuestRepo to add guest to the database
                        MessageBox.Show("Guest added successfully.");
                    }
                    else
                    {
                        guest.GuestId = selectedGuestId; // set the ID of the guest to be updated
                        _guestRepository.Update(guest); // Calls update from GuestRepo to update guest in the database
                        MessageBox.Show("Guest updated successfully.");
                    }
                    ClearForm(); //Clears the form fields after saving the guest information
                    LoadGuests(); //Reloads the guest data in the DataGridView after saving the guest information
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save guest information.\n\n" + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest to delete.");
                return;
            }
            else
            {
                DialogResult answer = MessageBox.Show("Are you sure to delete this guest?", "Confirm", MessageBoxButtons.YesNo);
                
                if (answer == DialogResult.Yes)
                {
                    _guestRepository.Delete(selectedGuestId); // Calls delete from GuestRepo to delete the guest from the database
                    MessageBox.Show("Guest deleted successfully.");
                    ClearForm(); //Clears the form fields after deleting the guest information
                    LoadGuests();
                }
                else
                {
                    return; // if the user clicks No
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

        private void dgvGuests_CellClick(object sender, DataGridViewCellEventArgs e) //event argument
        {
            if (e.RowIndex >= 0) // check if the clicked row index is valid
            {
                Guest guest = (Guest)dgvGuests.Rows[e.RowIndex].DataBoundItem;

                selectedGuestId = guest.GuestId; // set the selected guest ID to the clicked guest's ID
                txtGuestId.Text = guest.GuestId.ToString();
                txtFullName.Text = guest.Name; 
                txtPhone.Text = guest.Phone;
                txtEmail.Text = guest.Email;
                txtIdNumber.Text = guest.IdNumber;
                cmbClassification.SelectedItem = guest.Classification.ToString(); // set the selected item in the combo box to the clicked guest's classification
                btnSave.Text = "Update"; // change the button text to "Update" when a guest is selected for editing
            }
            else
            {
                return; // if the user clicked the header row, do nothing
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadGuests();
        }
        private void ConfigureGuestGrid()
        {
            dgvGuests.AutoGenerateColumns = false;

            colGuestId.DataPropertyName = nameof(Guest.GuestId);    
            colName.DataPropertyName = nameof(Guest.Name);
            colPhone.DataPropertyName = nameof(Guest.Phone);
            colEmail.DataPropertyName = nameof(Guest.Email);
            colIdNumber.DataPropertyName = nameof(Guest.IdNumber);
            colClassification.DataPropertyName = nameof(Guest.Classification);
        }

        private void LoadGuests()
        {
            try 
            {
                string keyword = txtSearch.Text.Trim(); //get the search keyword from the search text box
                if (keyword == "")
                {
                    dgvGuests.DataSource = _guestRepository.GetAllGuests(); //fetch current collection of guests
                                                                            //from the database and display them in the DataGridView  
                }
                else
                {
                    dgvGuests.DataSource = _guestRepository.Search(keyword); //fetch current collection of guests
                                                                             //from the database that match the search keyword and display them in the DataGridView  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load guests.\n\n" + ex.Message);
            }

        }

        private void ClearForm()
        {
            selectedGuestId = 0; // reset the selected guest ID to 0, indicating no guest is selected
            txtGuestId.Clear();
            txtFullName.Clear(); // Clear the text box for the guest's full name
            txtPhone.Clear(); // Clear the text box for the guest's phone number
            txtEmail.Clear(); // Clear the text box for the guest's email address
            txtIdNumber.Clear(); // Clear the text box for the guest's ID number
            cmbClassification.SelectedItem = "Regular"; // Reset the combo box for the guest's classification to "Regular"
            btnSave.Text = "Save"; // Reset the button text to "Save" when no guest is selected
        }

    }
}
