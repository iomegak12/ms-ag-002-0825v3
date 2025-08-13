using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;

namespace agenticai.app;

public static class MultiModalityModelAGAgent
{
    public static async Task RunAsync(string fileName = "", string imageType = "image/jpeg")
    {
        if (string.IsNullOrEmpty(fileName))
        {
            throw new ArgumentException("File name cannot be null or empty.", nameof(fileName));
        }

        var deploymentName = LLMConfiguration.GetDeploymentName();

        if (string.IsNullOrEmpty(deploymentName))
        {
            throw new InvalidOperationException("Deployment name is not set.");
        }

        var azureOpenAIClient = LLMConfiguration.GetAzureOpenAIClient();

        if (azureOpenAIClient == null)
        {
            throw new InvalidOperationException("Failed to create Azure OpenAI client.");
        }

        var agent = new OpenAIChatAgent(
            chatClient: azureOpenAIClient.GetChatClient(deploymentName),
            systemMessage: SystemPrompts.MultiModalityModelWithAGAgent,
            temperature: 0.7f,
            maxTokens: 2000,
            name: "MultiModalityModelAGAgent"
        )
            .RegisterMessageConnector()
            .RegisterPrintMessage();

        Console.WriteLine("MultiModalityModelAGAgent is ready.");

        var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "resources", "images", fileName);

        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException("Image file not found.", imagePath);
        }

        var imageBytes = await File.ReadAllBytesAsync(imagePath);
        var imageMessage = new ImageMessage(Role.User, BinaryData.FromBytes(imageBytes, imageType));
        var textMessage = new TextMessage(Role.User, "What is it in the image? analyze this image.");
        var multimodalMessage = new MultiModalMessage(Role.User, new List<IMessage> { imageMessage, textMessage });
        var response = await agent.SendAsync(multimodalMessage);

        if (response is TextMessage textResponse)
        {
            Console.WriteLine($"Response: {textResponse.GetContent()}");
        }
        else
        {
            Console.WriteLine($"Unexpected response type: {response.GetType().Name}");
        }

        await Task.CompletedTask;
    }

}