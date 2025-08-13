using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using OpenAI.Chat;

namespace agenticai.app
{
    public static class ToolsWithAGAgent
    {
        public static async Task<string> RunAsync(string input = "")
        {
            var client = LLMConfiguration.GetAzureOpenAIClient();
            var deploymentName = LLMConfiguration.GetDeploymentName();

            if (client == null || string.IsNullOrEmpty(deploymentName))
            {
                throw new InvalidOperationException("Failed to create Azure OpenAI client or deployment name is not set.");
            }

            var tools = new Tools();
            var toolsMiddleware = new FunctionCallMiddleware(
                functions:
                [
                    tools.UpperCaseFunctionContract,
                    tools.ConcatenateStringsFunctionContract,
                    tools.CalculateTaxFunctionContract
                ],
                functionMap: new Dictionary<string, Func<string, Task<string>>>
                {
                    { nameof(tools.UpperCase), tools.UpperCaseWrapper },
                    { nameof(tools.ConcatenateStrings), tools.ConcatenateStringsWrapper },
                    { nameof(tools.CalculateTax), tools.CalculateTaxWrapper }
                }
            );

            var agent = new OpenAIChatAgent(
                chatClient: client.GetChatClient(deploymentName),
                name: "AzureOpenAIAgent",
                systemMessage: SystemPrompts.ToolsWithAGAgent,
                temperature: 0.0f,
                maxTokens: 2000
            )
                .RegisterMessageConnector()
                .RegisterMiddleware(toolsMiddleware)
                .RegisterPrintMessage();

            Console.WriteLine("Agent is Ready with Tools");

            Console.WriteLine("Testing #1");
            var response1 = await agent.SendAsync("Convert this text to uppercase, Text: Sunil Marada");
            Console.WriteLine($"Response #1: {response1.GetContent()}");

            Console.WriteLine("Testing #2");
            var response2 = await agent.SendAsync("Concatenate the following strings, String 1: Damian, String 2: Spoltore with the separator *****");
            Console.WriteLine($"Response #2: {response2.GetContent()}");

            Console.WriteLine("Testing #3");
            var response3 = await agent.SendAsync("Calculate the tax for the following amount, Amount: 100 at the rate of 50%");
            Console.WriteLine($"Response #3: {response3.GetContent()}");

            Console.WriteLine("Testing #4");
            var response4 = await agent.SendAsync("Calculate the Tax on 2000 with 15% tariff and convert the only name from the text given to upper case, Priyanka Ganghishetty and she's from BLR");
            Console.WriteLine($"Response #4: {response4.GetContent()}");

            Console.WriteLine("End of the Application!");

            return string.Empty;
        }
    }
}