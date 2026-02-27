using KcoreApp1TestAzureFunction.Models;
using KcoreApp1TestAzureFunction.Models.Vehicles;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Net;

namespace KcoreApp1TestAzureFunction.Functions.Vehicles;

public class UpdateVehicleFunction
{
    [Function("UpdateVehicle")]
    [OpenApiOperation(operationId: "UpdateVehicle", tags: new[] { "Vehicles" })]
    [OpenApiRequestBody("application/json", typeof(UpdateVehicleRequest))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(ApiResponse<object>))]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "api/vehicles/{vehicleId}")] HttpRequestData req,
        string vehicleId)
    {
        var request = await req.ReadFromJsonAsync<UpdateVehicleRequest>();

        var response = req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new ApiResponse<object>
        {
            Message = "Vehicle updated (function stub).",
            Data = new
            {
                vehicleId,
                request.Reg,
                request.Model,
                request.OdometreReader
            }
        });

        return response;
    }
}