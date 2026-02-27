namespace KcoreApp1TestAzureFunction.Models.Drivers
{

    public record CreateDriverRequest(
        string DriverId,
        string DriverNumber,
        string DriverName
    );

}
