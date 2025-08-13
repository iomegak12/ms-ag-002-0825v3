using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using OpenAI.Chat;

namespace agenticai.app
{
    public static class CustomMiddlewareInAG
    {
        public static async Task<string> RunAsync(string input = "")
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new ArgumentException("Input cannot be null or empty.", nameof(input));
            }

            var client = LLMConfiguration.GetAzureOpenAIClient();
            var deploymentName = LLMConfiguration.GetDeploymentName();

            if (client == null || string.IsNullOrEmpty(deploymentName))
            {
                throw new InvalidOperationException("Failed to create Azure OpenAI client or deployment name is not set.");
            }

            var totalTokenCount = 0;

            var agent = new OpenAIChatAgent(
                chatClient: client.GetChatClient(deploymentName),
                name: "AzureOpenAIAgent",
                systemMessage: SystemPrompts.AzureOpenAIAssistant
            )
                .RegisterMiddleware(async (messages, option, agent, cancellationToken) =>
                {
                    var reply = await agent.GenerateReplyAsync(messages, option, cancellationToken);

                    if (reply is MessageEnvelope<ChatCompletion> chatCompletion)
                    {
                        var tokenCount = chatCompletion.Content.Usage?.TotalTokenCount ?? 0;

                        totalTokenCount += tokenCount;

                        Console.WriteLine($"Total token count so far: {totalTokenCount}");
                    }

                    return reply;
                })
                .RegisterMiddleware(new OpenAIChatRequestMessageConnector());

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