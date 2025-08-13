using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using OpenAI.Chat;

namespace agenticai.app
{
    public static class SimpleRAGMiddlewareInAGAgent
    {
        public static async Task<string> RunAsync(string input = "")
        {
            var client = LLMConfiguration.GetAzureOpenAIClient();
            var deploymentName = LLMConfiguration.GetDeploymentName();

            if (client == null || string.IsNullOrEmpty(deploymentName))
            {
                throw new InvalidOperationException("Failed to create Azure OpenAI client or deployment name is not set.");
            }

            var agent = new OpenAIChatAgent(
                chatClient: client.GetChatClient(deploymentName),
                name: "AzureOpenAIAgent",
                systemMessage: SystemPrompts.AzureOpenAIAssistant,
                temperature: 0.0f,
                maxTokens: 2000
            )
                .RegisterMessageConnector()
                .RegisterMiddleware(async (messages, options, agent, cancellationToken) =>
                {
                    var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
                    var todayMessage = new TextMessage(Role.System,
                        $"Today's date is {today}. Please use this information to answer the user's question if relevant.");

                    messages = messages.Concat([todayMessage]);

                    return await agent.GenerateReplyAsync(messages, options, cancellationToken);
                })
                .RegisterPrintMessage();

            var response = await agent.SendAsync(input);

            if (response is TextMessage textMessage)
            {
                Console.WriteLine($"Response: {textMessage.GetContent()}");

                return textMessage?.GetContent()!;
            }
            else
            {
                Console.WriteLine($"Unexpected response type: {response.GetType().Name}");
            }

            Console.WriteLine("No valid text response received.");

            return string.Empty;
        }
    }
}