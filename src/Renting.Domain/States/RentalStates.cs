using System;
using Renting.Domain.Entities;
using Renting.Domain.Enums;

namespace Renting.Domain.States
{
    /// <summary>Base type for rental lifecycle states.</summary>
    public abstract class RentalState
    {
        /// <summary>Closes the rental at the specified instant.</summary>
        public abstract void Close(Rental rental, DateTime atUtc);
        /// <summary>Returns state name.</summary>
        public abstract string Name { get; }
    }

    /// <summary>Active rental state.</summary>
    public sealed class ActiveRentalState : RentalState
    {
        /// <summary>Performs a close transition.</summary>
        public override void Close(Rental rental, DateTime atUtc)
        {
            if (rental.Status != RentalStatus.Active) throw new InvalidOperationException("Rental is not active.");
            rental.Close(atUtc);
        }
        /// <summary>Returns state name.</summary>
        public override string Name => nameof(RentalStatus.Active);
    }

    /// <summary>Closed rental state.</summary>
    public sealed class ClosedRentalState : RentalState
    {
        /// <summary>No operation for closed rentals.</summary>
        public override void Close(Rental rental, DateTime atUtc) { }
        /// <summary>Returns state name.</summary>
        public override string Name => nameof(RentalStatus.Closed);
    }
}
