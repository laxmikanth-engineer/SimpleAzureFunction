using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HelloFunction
{
    public static class Function1
    {
        [FunctionName("Function1")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function processed a request.");

            string name = req.Query["name"];

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);
            name = name ?? data?.name;

            string responseMessage = string.IsNullOrEmpty(name)
                ? "This HTTP triggered function executed successfully. Pass a name in the query string or in the request body for a personalized response."
                : $"Hello, {name}. This HTTP triggered function executed successfully.";

            return new OkObjectResult(responseMessage);
        }

        [FunctionName("HelloFunction")]
        public static IActionResult Run2(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            string name = req.Query["name"];

            if (string.IsNullOrEmpty(name))
            {
                return new BadRequestObjectResult($"The name parametor values is {name}, Please check again ");
            }

            return new OkObjectResult($"Hello, {name}! 👋");
        }

        [FunctionName("BlobFunction")]
        public static void Run3(
            [BlobTrigger("mycontainer/{name}", Connection = "AzureWebJobsStorage")] Stream blob,
            string name,
            ILogger log)
        {
            log.LogInformation($"📂 New blob detected: {name}, Size: {blob.Length} bytes");
        }

        [FunctionName("TimerFunction")]
        public static void Run4([TimerTrigger("0 */1 * * * *")] TimerInfo myTimer, ILogger logger)
        {
            logger.LogInformation($"⏰ Function executed at: {DateTime.Now}");
        }
    }
}
