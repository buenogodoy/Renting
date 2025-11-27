using System;
using Renting.Domain.Enums;
using Renting.Domain.ValueObjects;

namespace Renting.Domain.Entities
{
    /// <summary>Represents a rental transaction aggregate root.</summary>
    public sealed class Rental
    {
        /// <summary>Creates an active rental for a specific vehicle and customer.</summary>
        public Rental(RentalId id, VehicleId vehicleId, CustomerId customerId, DateTime startAtUtc)
        {
            Id = id.Value == default ? RentalId.New() : id;
            VehicleId = vehicleId.Value == default ? throw new ArgumentException("VehicleId is required.") : vehicleId;
            CustomerId = customerId;
            StartAtUtc = startAtUtc;
            Status = RentalStatus.Active;
        }

        /// <summary>Unique identifier.</summary>
        public RentalId Id { get; private set; }
        /// <summary>Vehicle identifier.</summary>
        public VehicleId VehicleId { get; private set; }
        /// <summary>Customer identifier.</summary>
        public CustomerId CustomerId { get; private set; }
        /// <summary>Start timestamp in UTC.</summary>
        public DateTime StartAtUtc { get; private set; }
        /// <summary>End timestamp in UTC.</summary>
        public DateTime? EndAtUtc { get; private set; }
        /// <summary>Current rental status.</summary>
        public RentalStatus Status { get; private set; }

        /// <summary>Closes the rental and sets the end timestamp.</summary>
        public void Close(DateTime endAtUtc)
        {
            if (Status == RentalStatus.Closed) return;
            if (endAtUtc < StartAtUtc) throw new InvalidOperationException("End date cannot be before start date.");
            EndAtUtc = endAtUtc;
            Status = RentalStatus.Closed;
        }
    }
}
