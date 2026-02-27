using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace KcoreApp1TestAzureFunction;

public class HelloWorldFunction
{
    private readonly ILogger<HelloWorldFunction> _logger;

    public HelloWorldFunction(ILogger<HelloWorldFunction> logger)
    {
        _logger = logger;
    }

    [Function("HelloWorld")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("HTTP trigger processed a request.");

        string? name = req.Query["name"];
        string responseMessage = string.IsNullOrEmpty(name)
            ? "Hello, World!"
            : $"Hello, {name}!";

        return new OkObjectResult(responseMessage);
    }
}
