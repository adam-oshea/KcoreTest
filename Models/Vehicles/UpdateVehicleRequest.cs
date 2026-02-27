namespace KcoreApp1TestAzureFunction.Models.Vehicles
{

    public record UpdateVehicleRequest(
        string Reg,
        string Model,
        int OdometreReader
    );

}
