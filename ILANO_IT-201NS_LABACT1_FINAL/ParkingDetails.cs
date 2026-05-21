using System;

namespace ILANO_IT_201NS_LABACT1_FINAL
{
    public enum VehicleType
    {
        Car,
        Motorcycle,
        Van
    }

    public class ParkingDetails
    {
        // Properties
        public string PlateNumber { get; set; }
        public VehicleType VehicleType { get; set; }
        public int HoursParked { get; set; }
        public int ParkingSlotNumber { get; set; }

        // Constructor
        public ParkingDetails(string plateNumber, VehicleType vehicleType, int hoursParked, int parkingSlotNumber)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            ParkingSlotNumber = parkingSlotNumber;
        }

        // Calculate parking fee based on vehicle type and hours parked
        public decimal CalculateParkingFee()
        {
            decimal hourlyRate = GetHourlyRate(VehicleType);
            decimal fee = hourlyRate * HoursParked;

            // Apply minimum fee (e.g., 1 hour minimum)
            if (fee < hourlyRate)
                fee = hourlyRate;

            return fee;
        }

        // Get hourly rate based on vehicle type
        private decimal GetHourlyRate(VehicleType type)
        {
            switch (type)
            {
                case VehicleType.Car:
                    return 50m; // PHP 50 per hour for cars
                case VehicleType.Motorcycle:
                    return 25m; // PHP 25 per hour for motorcycles
                case VehicleType.Van:
                    return 75m; // PHP 75 per hour for vans
                default:
                    return 50m;
            }
        }

        // Get vehicle information as a formatted string
        public string GetVehicleInformation()
        {
            return $"Plate Number: {PlateNumber}\nVehicle Type: {VehicleType}\nParking Slot: {ParkingSlotNumber}";
        }

        // Get parking duration as a formatted string
        public string GetParkingDuration()
        {
            return $"Hours Parked: {HoursParked} hour(s)";
        }

        // Get parking fee as a formatted string
        public string GetParkingFee()
        {
            decimal fee = CalculateParkingFee();
            return $"Parking Fee: PHP {fee:F2}";
        }

        // Get total amount to pay as a formatted string
        public string GetTotalAmountToPay()
        {
            decimal total = CalculateParkingFee();
            return $"Total Amount to Pay: PHP {total:F2}";
        }
    }
}
