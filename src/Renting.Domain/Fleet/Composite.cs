using Renting.Domain.ValueObjects;

namespace Renting.Domain.Fleet
{
    /// <summary>Component base for fleet composites.</summary>
    public abstract class FleetComponent
    {
        /// <summary>Returns the number of available vehicles under this component.</summary>
        public abstract int AvailableCount();
    }

    /// <summary>Leaf representing a vehicle reference.</summary>
    public sealed class VehicleLeaf : FleetComponent
    {
        /// <summary>Gets the vehicle identifier.</summary>
        public VehicleId VehicleId { get; }
        /// <summary>Gets whether the vehicle is available.</summary>
        public bool IsAvailable { get; }
        /// <summary>Creates a leaf instance.</summary>
        public VehicleLeaf(VehicleId id, bool isAvailable) { VehicleId = id; IsAvailable = isAvailable; }
        /// <summary>Returns availability count.</summary>
        public override int AvailableCount() => IsAvailable ? 1 : 0;
    }

    /// <summary>Composite group of fleet components.</summary>
    public sealed class FleetGroup : FleetComponent
    {
        private readonly List<FleetComponent> _children = new();
        /// <summary>Adds a child component.</summary>
        public FleetGroup Add(FleetComponent child) { _children.Add(child); return this; }
        /// <summary>Aggregates availability across children.</summary>
        public override int AvailableCount() => _children.Sum(c => c.AvailableCount());
    }
}
