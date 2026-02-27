namespace KcoreApp1TestAzureFunction.Models.Vehicles
{

    public record CreateVehicleRequest(
        string VehicleId,
        string Reg,
        string Model,
        int OdometreReader
    );

}
