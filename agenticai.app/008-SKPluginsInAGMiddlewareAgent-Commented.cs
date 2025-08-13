// These are like importing toys and tools we need to build our smart robot helper
using AutoGen.Core;           // Basic robot building blocks - like Lego pieces
using AutoGen.OpenAI;         // Tools to talk to a very smart AI friend (like ChatGPT)
using AutoGen.OpenAI.Extension; // Extra special tools for our AI friend
using AutoGen.SemanticKernel; // A special brain that makes our robot super smart
using Microsoft.SemanticKernel; // Microsoft's special robot brain tools

namespace agenticai.app; // This is like putting our code in a special toy box

// This is our main class - think of it like a recipe book for making a weather robot
public static class SKPluginsInAGMiddlewareAgent_WithComments
{
    // This is our main recipe that tells the computer how to make our smart weather robot
    public static async Task RunAsync()
    {
        // STEP 1: Create a super smart brain for our robot
        // Think of this like giving our robot the smartest brain possible!
        var kernel = Kernel.CreateBuilder()
            .AddAzureOpenAIChatCompletion(
                // We tell the brain which smart AI teacher to talk to
                deploymentName: LLMConfiguration.GetDeploymentName(),
                // This is like the address where our smart AI teacher lives
                endpoint: ConfigurationUtils.GetConfigurationValue("AzureOpenAI:ENDPOINT"),
                // This is like a secret password to talk to our AI teacher
                apiKey: ConfigurationUtils.GetConfigurationValue("AzureOpenAI:API_KEY")
            )
            .Build(); // Now we actually build the smart brain!

        // STEP 2: Create a special skill for our robot - knowing about weather!
        // This is like teaching our robot how to tell us about the weather
        var getWeatherFunction =
            KernelFunctionFactory.CreateFromMethod(
                // This is the actual skill - when someone asks about weather, here's what to do:
                method: (string location) => // The robot gets told a city name
                {
                    // Here's our robot's memory of weather in different cities
                    // It's like having a little notebook with weather info
                    var weatherData = new[]
                    {
                        // Each line is like a card with city info
                        new { Location = "New York", Temperature = "20°C", Condition = "Sunny" },
                        new { Location = "Los Angeles", Temperature = "25°C", Condition = "Cloudy" },
                        new { Location = "Chicago", Temperature = "15°C", Condition = "Rainy" },
                        new { Location = "London", Temperature = "10°C", Condition = "Foggy" },
                        new { Location = "Mumbai", Temperature = "30°C", Condition = "Humid" }
                    };

                    // Now the robot looks through its notebook to find the city
                    // It's like looking through cards to find the right one
                    var result = weatherData.FirstOrDefault(w => w.Location.Equals(location, StringComparison.OrdinalIgnoreCase));

                    // If the robot found the city, it tells us the weather
                    // If not, it says "I don't know about that city"
                    return result != null ?
                        $"The weather in {result.Location} is {result.Temperature} and {result.Condition}." : "Location not found.";
                },
                // Give this skill a name so our robot knows what it's called
                functionName: "GetWeather",
                // Explain what this skill does in simple words
                description: "Gets the weather information for a specific location."
            );

        // STEP 3: Put the weather skill into a special skill box
        // Think of this like putting the weather skill into a toolbox
        var getWeatherPlugin = kernel.CreatePluginFromFunctions("my_plugin", [getWeatherFunction]);
        
        // Create a special helper that lets our robot use its weather skill
        // This is like giving our robot hands so it can use its tools
        var kernelPluginMiddleware = new KernelPluginMiddleware(kernel, getWeatherPlugin);

        // STEP 4: Get the information we need to connect to our smart AI teacher
        // This is like getting the teacher's name
        var deploymentName = LLMConfiguration.GetDeploymentName();
        // This is like getting a phone to call the teacher
        var azureOpenAIClient = LLMConfiguration.GetAzureOpenAIClient();

        // STEP 5: Check if we have everything we need (like checking if we have all our toys)
        // If we don't have the teacher's name, we can't continue
        if (string.IsNullOrEmpty(deploymentName))
        {
            throw new ArgumentException("Deployment name is not configured.");
        }

        // If we don't have a way to call the teacher, we can't continue
        if (azureOpenAIClient == null)
        {
            throw new ArgumentException("Azure OpenAI client is not configured.");
        }

        // STEP 6: Create our actual robot agent!
        // This is like building the final robot with all its parts
        var agent = new OpenAIChatAgent(
            // Give the robot a way to talk to the smart AI teacher
            chatClient: azureOpenAIClient.GetChatClient(deploymentName),
            // Give the robot special instructions on how to behave
            systemMessage: SystemPrompts.SKPluginsInAGMiddlewareAgent,
            // Tell the robot how creative to be (0.7 means pretty creative!)
            temperature: 0.7f,
            // Tell the robot how much it's allowed to say (1000 words max)
            maxTokens: 1000,
            // Give our robot a name so we know who's talking
            name: "SKPluginsInAGMiddlewareAgent"
        )
            // Give the robot the ability to understand messages
            .RegisterMessageConnector()
            // Give the robot its weather skill toolbox
            .RegisterMiddleware(kernelPluginMiddleware)
            // Tell the robot to show us what it's thinking
            .RegisterPrintMessage();

        // STEP 7: Ask our robot a question about the weather!
        // This is like talking to our robot friend
        var response = await agent.SendAsync(
            new TextMessage(Role.User, @"What's the weather in new york?"));

        // STEP 8: Listen to what our robot says back to us
        // Check if the robot gave us a text answer
        if (response is TextMessage textResponse)
        {
            // Show us what the robot said
            Console.WriteLine($"Response: {textResponse.GetContent()}");
        }
        else
        {
            // If the robot said something weird, tell us
            Console.WriteLine("Unexpected response type.");
        }

        // STEP 9: Tell us that everything worked perfectly!
        Console.WriteLine("SK Plugins in AG Agent Middleware Completed Successfully.");
    }
}
