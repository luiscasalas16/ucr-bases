using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

namespace DemoAgentFramework.Agents;

/// <summary>
/// Creates an agent that answers questions using the configured chat model.
/// </summary>
internal static class BasicAgent
{
    public static AIAgent Create(IConfiguration configuration)
    {
        var (endpoint, model, apiKey) = GetSettings(configuration);

        // This experimental constructor configures the api-key header required by the proxy.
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

        // These instructions guide the tone and length of the agent's replies.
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

        // ASP.NET Core can read the key from the Agent__ApiKey environment variable.
        var apiKey =
            settings["ApiKey"]
            ?? throw new InvalidOperationException("Missing Agent:ApiKey configuration.");

        return (endpoint, model, apiKey);
    }
}
