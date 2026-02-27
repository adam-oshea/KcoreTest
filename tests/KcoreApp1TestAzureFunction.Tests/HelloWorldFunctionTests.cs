using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace KcoreApp1TestAzureFunction.Tests;

public class HelloWorldFunctionTests
{
    private readonly HelloWorldFunction _function;

    public HelloWorldFunctionTests()
    {
        var logger = Mock.Of<ILogger<HelloWorldFunction>>();
        _function = new HelloWorldFunction(logger);
    }

    private static HttpRequest BuildRequest(string? queryString = null)
    {
        var context = new DefaultHttpContext();
        if (queryString is not null)
            context.Request.QueryString = new QueryString(queryString);
        return context.Request;
    }

    [Fact]
    public void Run_WithNoName_ReturnsHelloWorld()
    {
        var request = BuildRequest();

        var result = _function.Run(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Hello, World!", ok.Value);
    }

    [Fact]
    public void Run_WithNameQueryParam_ReturnsPersonalisedGreeting()
    {
        var request = BuildRequest("?name=Alice");

        var result = _function.Run(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Hello, Alice!", ok.Value);
    }

    [Fact]
    public void Run_WithEmptyNameQueryParam_ReturnsHelloWorld()
    {
        var request = BuildRequest("?name=");

        var result = _function.Run(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Hello, World!", ok.Value);
    }

    [Theory]
    [InlineData("John")]
    [InlineData("María")]
    [InlineData("用户")]
    public void Run_WithVariousNames_ReturnsCorrectGreeting(string name)
    {
        var request = BuildRequest($"?name={Uri.EscapeDataString(name)}");

        var result = _function.Run(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal($"Hello, {name}!", ok.Value);
    }

    [Fact]
    public void Run_LogsInformationMessage()
    {
        var logger = new Mock<ILogger<HelloWorldFunction>>();
        var function = new HelloWorldFunction(logger.Object);
        var request = BuildRequest();

        function.Run(request);

        logger.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("HTTP trigger")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
