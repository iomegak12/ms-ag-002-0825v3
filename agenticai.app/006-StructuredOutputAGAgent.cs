using System.Text.Json;
using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using Json.Schema;
using Json.Schema.Generation;

namespace agenticai.app;

public static class StructuredOutputAGAgent
{
    public static async Task RunAsync()
    {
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
            systemMessage: SystemPrompts.StructuredOutputAGAgent,
            temperature: 0.0f,
            maxTokens: 2000,
            name: "StructuredOutputAGAgent"
        )
            .RegisterMessageConnector()
            .RegisterPrintMessage();

        var promptMessage = new TextMessage(Role.User, @"
            My name is Ramkumar Dhamodharan, and I'm almost 50+ years old, I live in Bengaluru and Madurai on/off.
            I enjoy cooking, reading, programming, especially teaching. My favorite book the How does the mind work.
            My email address for general communication is jd.ramkumar@gmail.com, and i'm reachable at +91-384983433.
            I have pet dog named Ganesh at my home and really good friend.

            My friend name is John Doe, and he is a software engineer living in San Francisco.
            He enjoys hiking, photography, and playing video games in his free time.
            His email address is john.doe@example.com, and his phone number is +1-555-123-4567.

            Both of us like to explore new technologies and share our knowledge with others.

            Another my friend name is Kevin Bacon, and he is an actor and musician living in Los Angeles.
            He enjoys playing guitar, cooking, and spending time with his family.
            His email address is kevin.bacon@example.com, and his phone number is +1-555-987-6543.

            All of us like to act in dramas and participate in community theater.
        ");

        var schemaBuilder = new JsonSchemaBuilder().FromType<People>();
        var schema = schemaBuilder.Build();
        var reply = await agent.GenerateReplyAsync(
            messages: [promptMessage],
            options: new GenerateReplyOptions
            {
                OutputSchema = schema
            }
        );

        var people = JsonSerializer.Deserialize<People>(reply?.GetContent()!);

        if (people == null)
        {
            throw new InvalidOperationException("Failed to deserialize reply content.");
        }

        foreach (Person person in people.PersonList)
        {
            Console.WriteLine(person);
        }

        Console.WriteLine("Structured output processing completed Successfully!");
    }
}