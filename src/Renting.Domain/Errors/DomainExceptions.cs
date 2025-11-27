namespace Renting.Domain.Errors;


public class VehicleTooOldException : Exception
{
    public VehicleTooOldException() : base("La flota no admite vehículos con antigüedad superior a 5 años.") { }
}


public class ActiveRentalExistsException : Exception
{
    public ActiveRentalExistsException() : base("La persona ya tiene un alquiler activo.") { }
}


public class VehicleNotAvailableException : Exception
{
    public VehicleNotAvailableException() : base("El vehículo no está disponible para alquilar.") { }
}