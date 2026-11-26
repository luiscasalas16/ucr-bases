using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

namespace DemoAgentFramework.Agents;

internal static class BasicAgent
{
    public static AIAgent Create(IConfiguration configuration)
    {
        var (endpoint, model, apiKey) = GetSettings(configuration);

#pragma warning disable OPENAI001
        var client = new OpenAIClient(
            ApiKeyAuthenticationPolicy.CreateHeaderApiKeyPolicy(
                new ApiKeyCredential(apiKey),
                "api-key"
            ),
            new OpenAIClientOptions { Endpoint = endpoint }
        );
#pragma warning restore OPENAI001

        ChatClient chatClient = client.GetChatClient(model);

        return chatClient.AsAIAgent(
            instructions: "You are a friendly assistant. Keep your answers brief."
        );
    }

    private static (Uri endpoint, string model, string apiKey) GetSettings(
        IConfiguration configuration
    )
    {
        var settings = configuration.GetRequiredSection("Agent");

        var endpoint =
            settings.GetValue<Uri>("Endpoint")
            ?? throw new InvalidOperationException("Missing Agent:Endpoint configuration.");

        var model =
            settings["Model"]
            ?? throw new InvalidOperationException("Missing Agent:Model configuration.");

        var apiKey =
            settings["ApiKey"]
            ?? throw new InvalidOperationException("Missing Agent:ApiKey configuration.");

        return (endpoint, model, apiKey);
    }
}
