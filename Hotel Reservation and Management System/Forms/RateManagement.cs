using Hotel_Reservation_and_Management_System.Interface;
using System;
using System.Drawing;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Models;
using Hotel_Reservation_and_Management_System.Configuration;

namespace Hotel_Reservation_and_Management_System
{
    public partial class RateManagement : Form
    {
        private readonly IRateRepository _rateRepository;
        private int selectedRateId = 0;
        public RateManagement()
        {
            InitializeComponent();

            ConfigureRateGrid();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _rateRepository = RepositoryFactory.CreateRateRepository();

            LoadRates();
        }

        private void RateManagement_Load(object sender, EventArgs e)
        {
            LoadRates();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Makes sure the user filled in the boxes
            if (cmbRoomType.Text == "" || cmbSeason.Text == "" ||
                txtBaseRate.Text.Trim() == "" || cmbStatus.Text == "")
            {
                MessageBox.Show("Please fill in Room Type, Season, Base Rate, and Status.");
                return;
            }
            else
            {
                if (!decimal.TryParse(txtBaseRate.Text.Trim(), out decimal baseRate) || baseRate <= 0)
                {
                    MessageBox.Show("Please enter a valid positive Base Rate.");
                    return;
                }

                RatePlan ratePlan = new RatePlan();

                ratePlan.RoomType = cmbRoomType.Text;
                ratePlan.Season = cmbSeason.Text;
                ratePlan.BaseRate = baseRate;
                ratePlan.WeekendSurcharge = nudWeekendSurcharge.Value;
                ratePlan.EffectiveFrom = dtpEffectiveFrom.Value;
                ratePlan.EffectiveTo = dtpEffectiveTo.Value;
                ratePlan.Status = Enum.Parse<RateStatus>(cmbStatus.Text);
                ratePlan.Description = txtDescription.Text.Trim();

                try
                {
                    if (selectedRateId == 0)
                    {
                        // if selectedRateId is 0, it means we are adding a new rate

                        _rateRepository.AddRatePlan(ratePlan);
                        MessageBox.Show("Rate Added Successfully!");
                    }
                    else
                    {
                        ratePlan.RateId = selectedRateId;

                        _rateRepository.UpdateRatePlan(ratePlan);
                        MessageBox.Show("Rate Updated Successfully!");
                    }

                    ClearForm();
                    LoadRates();
                }
                catch
                {
                    MessageBox.Show("Could not save rate.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRateId == 0)
            {
                MessageBox.Show("Please select a rate in the list first.");
                return;
            }
            else
            {
                // Ask the user for confirmation before deleting the rate
                DialogResult answer = MessageBox.Show(
                    "Are you sure to delete this rate?",
                    "Confirm",
                    MessageBoxButtons.YesNo
                );

                if (answer == DialogResult.Yes)
                {
                    _rateRepository.DeleteRatePlan(selectedRateId);

                    MessageBox.Show("Rate Deleted Successfully!");

                    ClearForm();
                    LoadRates();
                }
                else
                {
                    return;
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

        private void dgvRates_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            else
            {
                // Get the RatePlan that belongs to the clicked row
                RatePlan ratePlan = (RatePlan)dgvRates.Rows[e.RowIndex].DataBoundItem;

                selectedRateId = ratePlan.RateId;

                txtRateId.Text = ratePlan.RateId.ToString();
                cmbRoomType.SelectedItem = ratePlan.RoomType;
                cmbSeason.SelectedItem = ratePlan.Season;
                txtBaseRate.Text = ratePlan.BaseRate.ToString();
                nudWeekendSurcharge.Value = ratePlan.WeekendSurcharge;
                dtpEffectiveFrom.Value = ratePlan.EffectiveFrom;
                dtpEffectiveTo.Value = ratePlan.EffectiveTo;
                cmbStatus.SelectedItem = ratePlan.Status.ToString();
                txtDescription.Text = ratePlan.Description;

                btnSave.Text = "Update Rate";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRates();
        }
        private void ConfigureRateGrid()
        {
            dgvRates.AutoGenerateColumns = false;

            // Connects DataGridView columns to RatePlan properties
            colRateId.DataPropertyName = nameof(RatePlan.RateId);
            colRoomType.DataPropertyName = nameof(RatePlan.RoomType);
            colSeason.DataPropertyName = nameof(RatePlan.Season);
            colBaseRate.DataPropertyName = nameof(RatePlan.BaseRate);
            colWeekend.DataPropertyName = nameof(RatePlan.WeekendSurcharge);
            colEffectiveFrom.DataPropertyName = nameof(RatePlan.EffectiveFrom);
            colEffectiveTo.DataPropertyName = nameof(RatePlan.EffectiveTo);
            colStatus.DataPropertyName = nameof(RatePlan.Status);
            colDescription.DataPropertyName = nameof(RatePlan.Description);

        }
        private void LoadRates()
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "")
            {
                dgvRates.DataSource = _rateRepository.GetRatePlans();
            }
            else
            {
                dgvRates.DataSource = _rateRepository.Search(keyword);
            }
        }
        private void ClearForm()
        {
            selectedRateId = 0;

            txtRateId.Clear();
            cmbRoomType.SelectedIndex = -1;
            cmbSeason.SelectedIndex = -1;
            txtBaseRate.Clear();
            nudWeekendSurcharge.Value = 0;
            dtpEffectiveFrom.Value = DateTime.Today;
            dtpEffectiveTo.Value = DateTime.Today;
            cmbStatus.SelectedItem = RateStatus.Active.ToString();
            txtDescription.Clear();

            btnSave.Text = "Save Rate";
        }
    }
}
