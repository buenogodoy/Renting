namespace Renting.Domain.Enums
{
    /// <summary>
    /// Represents the lifecycle availability of a vehicle.
    /// </summary>
    public enum VehicleStatus
    {
        /// <summary>
        /// Vehicle is available to be rented.
        /// </summary>
        Available = 0,

        /// <summary>
        /// Vehicle is currently rented.
        /// </summary>
        Rented = 1,

        /// <summary>
        /// Vehicle has been retired from the active fleet and cannot be rented.
        /// </summary>
        Retired = 2
    }
}
