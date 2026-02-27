using KcoreApp1TestAzureFunction.Models;
using KcoreApp1TestAzureFunction.Models.Drivers;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Net;


namespace KcoreApp1TestAzureFunction.Functions.Drivers;

public class CreateDriverFunction
{
    [Function("CreateDriver")]
    [OpenApiOperation(operationId: "CreateDriver", tags: new[] { "Drivers" })]
    [OpenApiRequestBody("application/json", typeof(CreateDriverRequest))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(ApiResponse<CreateDriverRequest>))]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "api/drivers")] HttpRequestData req)
    {
        var request = await req.ReadFromJsonAsync<CreateDriverRequest>();

        var response = req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new ApiResponse<CreateDriverRequest>
        {
            Message = "Driver created (function stub).",
            Data = request
        });

        return response;
    }
}