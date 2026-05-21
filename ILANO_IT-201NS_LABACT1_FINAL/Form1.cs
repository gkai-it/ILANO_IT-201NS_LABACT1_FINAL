using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ILANO_IT_201NS_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        private ParkingDetails parkingDetails;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtPlateNumber.Text))
                {
                    MessageBox.Show("Please enter a plate number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPlateNumber.Focus();
                    return;
                }

                if (cmbVehicleType.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a vehicle type.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbVehicleType.Focus();
                    return;
                }

                int hoursParked = (int)nudHoursParked.Value;
                if (hoursParked <= 0)
                {
                    MessageBox.Show("Hours parked must be greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudHoursParked.Focus();
                    return;
                }

                int parkingSlot = (int)nudParkingSlot.Value;
                if (parkingSlot <= 0)
                {
                    MessageBox.Show("Parking slot number must be greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudParkingSlot.Focus();
                    return;
                }

                // Get plate number and vehicle type
                string plateNumber = txtPlateNumber.Text.Trim();
                VehicleType vehicleType = (VehicleType)cmbVehicleType.SelectedIndex;

                // Create parking details object
                parkingDetails = new ParkingDetails(plateNumber, vehicleType, hoursParked, parkingSlot);

                // Display results
                txtVehicleInfo.Text = parkingDetails.GetVehicleInformation();
                txtParkingDuration.Text = parkingDetails.GetParkingDuration();
                txtParkingFee.Text = parkingDetails.GetParkingFee();
                txtTotalAmount.Text = parkingDetails.GetTotalAmountToPay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all input fields
            txtPlateNumber.Clear();
            cmbVehicleType.SelectedIndex = -1;
            nudHoursParked.Value = 1;
            nudParkingSlot.Value = 1;

            // Clear all output fields
            txtVehicleInfo.Clear();
            txtParkingDuration.Clear();
            txtParkingFee.Clear();
            txtTotalAmount.Clear();

            // Reset focus
            txtPlateNumber.Focus();
        }
    }
}
