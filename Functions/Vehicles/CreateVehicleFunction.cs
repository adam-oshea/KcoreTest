using KcoreApp1TestAzureFunction.Models;
using KcoreApp1TestAzureFunction.Models.Vehicles;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Net;

namespace KcoreApp1TestAzureFunction.Functions.Vehicles;

public class CreateVehicleFunction
{
    [Function("CreateVehicle")]
    [OpenApiOperation(operationId: "CreateVehicle", tags: new[] { "Vehicles" })]
    [OpenApiRequestBody("application/json", typeof(CreateVehicleRequest))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(ApiResponse<CreateVehicleRequest>))]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "api/vehicles")] HttpRequestData req)
    {
        var request = await req.ReadFromJsonAsync<CreateVehicleRequest>();

        var response = req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new ApiResponse<CreateVehicleRequest>
        {
            Message = "Vehicle created (function stub).",
            Data = request
        });

        return response;
    }
}