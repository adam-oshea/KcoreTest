using KcoreApp1TestAzureFunction.Models;
using KcoreApp1TestAzureFunction.Models.Drivers;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Net;

namespace KcoreApp1TestAzureFunction.Functions.Drivers;

public class UpdateDriverFunction
{
    [Function("UpdateDriver")]
    [OpenApiOperation(operationId: "UpdateDriver", tags: new[] { "Drivers" })]
    [OpenApiRequestBody("application/json", typeof(UpdateDriverRequest))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(ApiResponse<object>))]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "api/drivers/{driverId}")] HttpRequestData req,
        string driverId)
    {
        var request = await req.ReadFromJsonAsync<UpdateDriverRequest>();

        var response = req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new ApiResponse<object>
        {
            Message = "Driver updated (function stub).",
            Data = new
            {
                driverId,
                request.DriverNumber,
                request.DriverName
            }
        });

        return response;
    }
}