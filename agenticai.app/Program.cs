
using System;
using System.Threading.Tasks;

namespace agenticai.app
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nSelect an option:");

                Console.WriteLine("1. Run SimpleConnectWithAzureOpenAI");
                Console.WriteLine("2. Run CustomMiddlewareInAG");
                Console.WriteLine("3. Run SimpleRAGMiddlewareInAGAgent");
                Console.WriteLine("4. Run ToolsWithAGAgent");
                Console.WriteLine("5. Run MultiModalityModelAGAgent");
                Console.WriteLine("6. Run MultiModalityModelAGAgent with Visual Chart");
                Console.WriteLine("7. Run StructuredOutputAGAgent");
                Console.WriteLine("8. Run SimpleSKIntegrationWithAGAgent");
                Console.WriteLine("9. Run SKPluginsInAGMiddlewareAgent");

                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            Console.Write("Enter input for Azure OpenAI: ");
                            var input = Console.ReadLine() ?? string.Empty;
                            try
                            {
                                var result = await SimpleConnectWithAzureOpenAI.RunAsync(input);
                                Console.WriteLine($"Result: {result}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "2":
                        {
                            var newQuestion = "How does Microsoft Azure OpenAI Service work?";

                            try
                            {
                                var result = await CustomMiddlewareInAG.RunAsync(newQuestion);
                                Console.WriteLine($"Result: {result}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "3":
                        {
                            try
                            {
                                var input = "What's todays date?";
                                var result = await SimpleRAGMiddlewareInAGAgent.RunAsync(input);

                                Console.WriteLine($"Result: {result}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "4":
                        {
                            try
                            {
                                var result = await ToolsWithAGAgent.RunAsync();

                                Console.WriteLine($"Result: {result}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "5":
                        {
                            var fileName = "jeep-wrangler-deep-forest.jpg";

                            try
                            {
                                await MultiModalityModelAGAgent.RunAsync(fileName);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "6":
                        {
                            var fileName = "USMortgageRate.png";

                            try
                            {
                                await MultiModalityModelAGAgent.RunAsync(fileName, "image/png");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "7":
                        {
                            try
                            {
                                await StructuredOutputAGAgent.RunAsync();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "8":
                        {
                            try
                            {
                                await SimpleSKIntegrationWithAGAgent.RunAsync();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "9":
                        {
                            try
                            {
                                await SKPluginsInAGMiddlewareAgent.RunAsync();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;
                        }
                    case "0":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}
