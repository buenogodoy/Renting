using System;

namespace Renting.Domain.ValueObjects
{
    /// <summary>
    /// Represents a strong-typed identifier for a vehicle.
    /// </summary>
    public readonly record struct VehicleId(Guid Value)
    {
        /// <summary>
        /// Creates a new vehicle identifier.
        /// </summary>
        public static VehicleId New() => new VehicleId(Guid.NewGuid());

        /// <summary>
        /// Implicit conversion to Guid.
        /// </summary>
        public static implicit operator Guid(VehicleId id) => id.Value;

        /// <summary>
        /// Implicit conversion from Guid.
        /// </summary>
        public static implicit operator VehicleId(Guid value) => new VehicleId(value);

        /// <summary>
        /// Tries to parse a vehicle identifier from text.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> input, out VehicleId id)
        {
            var ok = Guid.TryParse(input, out var guid);
            id = ok ? new VehicleId(guid) : default;
            return ok;
        }
    }

    /// <summary>
    /// Represents a strong-typed identifier for a rental.
    /// </summary>
    public readonly record struct RentalId(Guid Value)
    {
        /// <summary>
        /// Creates a new rental identifier.
        /// </summary>
        public static RentalId New() => new RentalId(Guid.NewGuid());

        /// <summary>
        /// Implicit conversion to Guid.
        /// </summary>
        public static implicit operator Guid(RentalId id) => id.Value;

        /// <summary>
        /// Implicit conversion from Guid.
        /// </summary>
        public static implicit operator RentalId(Guid value) => new RentalId(value);

        /// <summary>
        /// Tries to parse a rental identifier from text.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> input, out RentalId id)
        {
            var ok = Guid.TryParse(input, out var guid);
            id = ok ? new RentalId(guid) : default;
            return ok;
        }
    }

    /// <summary>
    /// Represents a strong-typed identifier for a customer.
    /// </summary>
    public readonly record struct CustomerId(string Value)
    {
        /// <summary>
        /// Creates a new customer identifier from text.
        /// </summary>
        public static CustomerId Create(ReadOnlySpan<char> input)
        {
            if (input.IsEmpty)
            {
                throw new ArgumentException("CustomerId is required.");
            }

            var normalized = Utilities.NameNormalizer.Normalize(input);
            if (normalized.Length == 0)
            {
                throw new ArgumentException("CustomerId is required.");
            }

            return new CustomerId(normalized);
        }

        /// <summary>
        /// Implicit conversion to string.
        /// </summary>
        public static implicit operator string(CustomerId id) => id.Value;

        /// <summary>
        /// Implicit conversion from string.
        /// </summary>
        public static implicit operator CustomerId(string value) => Create(value.AsSpan());

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
