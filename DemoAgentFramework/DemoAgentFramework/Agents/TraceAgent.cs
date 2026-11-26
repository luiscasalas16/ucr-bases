using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

namespace DemoAgentFramework.Agents;

/// <summary>
/// Creates an agent that answers questions using the configured chat model and writes token usage and remaining quota to the console.
/// </summary>
internal static class TraceAgent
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
            new OpenAIClientOptions
            {
                Endpoint = endpoint,
                // The transport sends HTTP requests to the provider through ApiTokenHandler.
                Transport = new HttpClientPipelineTransport(new HttpClient(new ApiTokenHandler())),
            }
        );
#pragma warning restore OPENAI001

        ChatClient chatClient = client.GetChatClient(model);

        return chatClient.AsAIAgent(
            instructions: "You are a friendly assistant. Keep your answers brief."
        );
    }

    class ApiTokenHandler : DelegatingHandler
    {
        public ApiTokenHandler()
            : base(new HttpClientHandler()) { }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var response = await base.SendAsync(request, cancellationToken);

            // These optional proxy headers report token usage for the request and the remaining quota.
            if (response.Headers.TryGetValues("x-tokens-consumed", out var consumed))
                Console.WriteLine($"Tokens consumed in call: {consumed.First()}");

            if (response.Headers.TryGetValues("x-remaining-quota-tokens", out var remaining))
                Console.WriteLine($"Tokens quota remaining in subscription : {remaining.First()}");

            return response;
        }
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
