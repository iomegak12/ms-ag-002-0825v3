using AutoGen.Core;
using AutoGen.SemanticKernel;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;

namespace agenticai.app;

public static class SimpleSKIntegrationWithAGAgent
{
    public static async Task RunAsync(string input = "")
    {
        var kernel = Kernel.CreateBuilder()
            .AddAzureOpenAIChatCompletion(
                deploymentName: LLMConfiguration.GetDeploymentName(),
                endpoint: ConfigurationUtils.GetConfigurationValue("AzureOpenAI:ENDPOINT"),
                apiKey: ConfigurationUtils.GetConfigurationValue("AzureOpenAI:API_KEY")
            )
            .Build();

        var chatAgent = new ChatCompletionAgent
        {
            Kernel = kernel,
            Name = "ChatCompletionAgent",
            Description = "A chat agent for completing conversations."
        };

        var agAgent =
            new SemanticKernelChatCompletionAgent(chatAgent)
                .RegisterMiddleware(new SemanticKernelChatMessageContentConnector())
                .RegisterPrintMessage();

        var reply = await agAgent.SendAsync(
            @"How do you deploy Azure OpenAI Models for production in Azure?");

        if (reply is TextMessage textMessage)
        {
            Console.WriteLine($"Reply: {textMessage.GetContent()}");
        }
        else
        {
            Console.WriteLine($"Unexpected reply type: {reply.GetType().Name}");
        }

        Console.WriteLine("RunAsync completed successfully.");
    }
}