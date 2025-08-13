using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using AutoGen.SemanticKernel;
using Microsoft.SemanticKernel;

namespace agenticai.app;

public static class SKPluginsInAGMiddlewareAgent
{
    public static async Task RunAsync()
    {
        var kernel = Kernel.CreateBuilder()
            .AddAzureOpenAIChatCompletion(
                deploymentName: LLMConfiguration.GetDeploymentName(),
                endpoint: ConfigurationUtils.GetConfigurationValue("AzureOpenAI:ENDPOINT"),
                apiKey: ConfigurationUtils.GetConfigurationValue("AzureOpenAI:API_KEY")
            )
            .Build();

        var getWeatherFunction =
            KernelFunctionFactory.CreateFromMethod(
                method: (string location) =>
                {
                    var weatherData = new[]
                    {
                        new { Location = "New York", Temperature = "20°C", Condition = "Sunny" },
                        new { Location = "Los Angeles", Temperature = "25°C", Condition = "Cloudy" },
                        new { Location = "Chicago", Temperature = "15°C", Condition = "Rainy" },
                        new { Location = "London", Temperature = "10°C", Condition = "Foggy" },
                        new { Location = "Mumbai", Temperature = "30°C", Condition = "Humid" }
                    };

                    var result = weatherData.FirstOrDefault(w => w.Location.Equals(location, StringComparison.OrdinalIgnoreCase));

                    return result != null ?
                        $"The weather in {result.Location} is {result.Temperature} and {result.Condition}." : "Location not found.";
                },
                functionName: "GetWeather",
                description: "Gets the weather information for a specific location."
            );

        var getWeatherPlugin = kernel.CreatePluginFromFunctions("my_plugin", [getWeatherFunction]);
        var kernelPluginMiddleware = new KernelPluginMiddleware(kernel, getWeatherPlugin);

        var deploymentName = LLMConfiguration.GetDeploymentName();
        var azureOpenAIClient = LLMConfiguration.GetAzureOpenAIClient();

        if (string.IsNullOrEmpty(deploymentName))
        {
            throw new ArgumentException("Deployment name is not configured.");
        }

        if (azureOpenAIClient == null)
        {
            throw new ArgumentException("Azure OpenAI client is not configured.");
        }

        var agent = new OpenAIChatAgent(
            chatClient: azureOpenAIClient.GetChatClient(deploymentName),
            systemMessage: SystemPrompts.SKPluginsInAGMiddlewareAgent,
            temperature: 0.7f,
            maxTokens: 1000,
            name: "SKPluginsInAGMiddlewareAgent"
        )
            .RegisterMessageConnector()
            .RegisterMiddleware(kernelPluginMiddleware)
            .RegisterPrintMessage();

        var response = await agent.SendAsync(
            new TextMessage(Role.User, @"What's the weather in new york?"));

        if (response is TextMessage textResponse)
        {
            Console.WriteLine($"Response: {textResponse.GetContent()}");
        }
        else
        {
            Console.WriteLine("Unexpected response type.");
        }

        Console.WriteLine("SK Plugins in AG Agent Middleware Completed Successfully.");
    }
}