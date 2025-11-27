using System;
using Renting.Domain.Enums;
using Renting.Domain.Utilities;
using Renting.Domain.ValueObjects;

namespace Renting.Domain.Entities
{
    /// <summary>
    /// Represents a fleet vehicle aggregate root.
    /// </summary>
    public sealed class Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class enforcing manufacturing window constraints.
        /// </summary>
        /// <param name="id">Strong-typed vehicle identifier.</param>
        /// <param name="vin">Vehicle identification number.</param>
        /// <param name="make">Vehicle manufacturer name.</param>
        /// <param name="model">Vehicle model name.</param>
        /// <param name="manufacturedAtUtc">Manufacturing date in UTC.</param>
        /// <param name="currentUtc">Current date in UTC used for validation.</param>
        /// <exception cref="ArgumentException">Thrown when input data is invalid.</exception>
        public Vehicle(
            VehicleId id,
            string vin,
            string make,
            string model,
            DateTime manufacturedAtUtc,
            DateTime currentUtc)
        {
            Id = id.Value == default ? VehicleId.New() : id;
            Vin = ValidateVin(vin);
            Make = ValidateName(make);
            Model = ValidateName(model);
            ManufacturedAtUtc = manufacturedAtUtc;

            if (manufacturedAtUtc > currentUtc)
            {
                throw new ArgumentException("Manufacturing date cannot be in the future.", nameof(manufacturedAtUtc));
            }

            Status = VehicleStatus.Available;
        }

        /// <summary>
        /// Gets the strong-typed vehicle identifier.
        /// </summary>
        public VehicleId Id { get; }

        /// <summary>
        /// Gets the normalized vehicle identification number.
        /// </summary>
        public string Vin { get; private set; }

        /// <summary>
        /// Gets the normalized vehicle manufacturer name.
        /// </summary>
        public string Make { get; private set; }

        /// <summary>
        /// Gets the normalized vehicle model name.
        /// </summary>
        public string Model { get; private set; }

        /// <summary>
        /// Gets the manufacturing date in UTC.
        /// </summary>
        public DateTime ManufacturedAtUtc { get; }

        /// <summary>
        /// Gets the current status of the vehicle.
        /// </summary>
        public VehicleStatus Status { get; private set; }

        /// <summary>
        /// Determines whether the vehicle is currently available for renting.
        /// </summary>
        /// <returns><c>true</c> if the vehicle is available; otherwise, <c>false</c>.</returns>
        public bool IsAvailable()
        {
            return Status == VehicleStatus.Available;
        }

        /// <summary>
        /// Marks this vehicle as rented.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the vehicle is already rented or retired.</exception>
        public void MarkRented()
        {
            if (Status == VehicleStatus.Rented)
            {
                throw new InvalidOperationException("Vehicle already rented.");
            }

            if (Status == VehicleStatus.Retired)
            {
                throw new InvalidOperationException("Retired vehicles cannot be rented.");
            }

            Status = VehicleStatus.Rented;
        }

        /// <summary>
        /// Marks this vehicle as available.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the vehicle is retired.</exception>
        public void MarkAvailable()
        {
            if (Status == VehicleStatus.Retired)
            {
                throw new InvalidOperationException("Retired vehicles cannot be set as available.");
            }

            if (Status == VehicleStatus.Available)
            {
                return;
            }

            Status = VehicleStatus.Available;
        }

        /// <summary>
        /// Marks this vehicle as permanently retired from the fleet.
        /// </summary>
        public void MarkRetired()
        {
            if (Status == VehicleStatus.Retired)
            {
                return;
            }

            Status = VehicleStatus.Retired;
        }

        /// <summary>
        /// Normalizes and validates a VIN value used as part of the aggregate state.
        /// </summary>
        /// <param name="input">Input VIN value.</param>
        /// <returns>Normalized VIN.</returns>
        /// <exception cref="ArgumentException">Thrown when the VIN is missing or invalid.</exception>
        private static string ValidateVin(string input)
        {
            var normalized = (input ?? string.Empty).Trim().ToUpperInvariant();

            if (normalized.Length == 0)
            {
                throw new ArgumentException("VIN is required.");
            }

            // Typical VIN length is 17 characters; a minimal length check avoids obviously invalid values.
            if (normalized.Length < 5)
            {
                throw new ArgumentException("VIN is too short.");
            }

            return normalized;
        }

        /// <summary>
        /// Normalizes and validates a short text field used as part of the aggregate state.
        /// </summary>
        /// <param name="input">Input text.</param>
        /// <returns>Normalized text.</returns>
        /// <exception cref="ArgumentException">Thrown when the normalized text is empty.</exception>
        private static string ValidateName(string input)
        {
            var normalized = NameNormalizer.Normalize(input.AsSpan());
            if (normalized.Length == 0)
            {
                throw new ArgumentException("Field is required.");
            }

            return normalized;
        }
    }
}
