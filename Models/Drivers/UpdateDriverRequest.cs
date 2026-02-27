namespace KcoreApp1TestAzureFunction.Models.Drivers
{

    public record UpdateDriverRequest(
        string DriverNumber,
        string DriverName
    );

}
