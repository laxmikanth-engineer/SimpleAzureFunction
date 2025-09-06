using Grpc.Net.Client.Balancer;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace HelloFunction
{
    public class HelloWorld
    {

        private readonly ILogger _logger;

        public HelloWorld(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<HelloWorld>();
        }

        [FunctionName("HelloWorld")]
        public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("Http Trigger Executed");

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.WriteString("Hello from Azure Function");

            return response;

        }
    }
}
