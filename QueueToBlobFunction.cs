using System;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;

namespace HelloFunction
{
    public static class QueueToBlobFunction
    {
        [FunctionName("QueueToBlobFunction")]
        public static void Run([QueueTrigger("myqueue", Connection = "AzureWebJobsStorage")]string queueMessage,
            [Blob("processed/{rand-guid}.txt", System.IO.FileAccess.Write, Connection ="AzureWebJobsStorage")] out string blobOutput,
            ILogger log)
        {
            log.LogInformation($"Queue message received: {queueMessage}");

            // process message
            blobOutput = $"Processed at {DateTime.UtcNow} : {queueMessage}";
        }
    }
}
