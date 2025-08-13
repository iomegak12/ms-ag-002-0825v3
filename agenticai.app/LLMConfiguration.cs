using Azure.AI.OpenAI;

namespace agenticai.app
{
    public static class LLMConfiguration
    {
        public static AzureOpenAIClient GetAzureOpenAIClient()
        {
            var apiKey = ConfigurationUtils.GetConfigurationValue("AzureOpenAI:API_KEY");
            var endpoint = ConfigurationUtils.GetConfigurationValue("AzureOpenAI:ENDPOINT");

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(endpoint))
            {
                throw new InvalidOperationException("Azure OpenAI configuration is not set.");
            }

            var client = new AzureOpenAIClient(
                new Uri(endpoint),
                new System.ClientModel.ApiKeyCredential(apiKey)
            );

            return client;
        }

        public static string GetDeploymentName()
        {
            var deploymentName = ConfigurationUtils.GetConfigurationValue("AzureOpenAI:DEPLOYMENT_NAME");

            if (string.IsNullOrEmpty(deploymentName))
            {
                throw new InvalidOperationException("Azure OpenAI deployment name is not set.");
            }

            return deploymentName;
        }
    }
}