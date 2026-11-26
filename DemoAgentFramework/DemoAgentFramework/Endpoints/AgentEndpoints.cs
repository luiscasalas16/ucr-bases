using DemoAgentFramework.Agents;

namespace DemoAgentFramework.Endpoints;

internal static class AgentEndpoints
{
    public static IEndpointRouteBuilder MapAgentEndpoints(this IEndpointRouteBuilder builder)
    {
        var agentGroup = builder.MapGroup("/agent").WithTags("Agent Examples");

        agentGroup.MapGet("/BasicMessage", BasicMessage);
        agentGroup.MapGet("/TraceMessage", TraceMessage);

        return builder;
    }

    // Both routes read question from the query string and use the default value if it is omitted.
    static async Task<Answer> BasicMessage(
        IConfiguration configuration,
        string question = "What is the largest city in Costa Rica?"
    )
    {
        var agent = BasicAgent.Create(configuration);

        var response = await agent.RunAsync(question);

        return new Answer(response.Text);
    }

    static async Task<Answer> TraceMessage(
        IConfiguration configuration,
        string question = "What is the largest city in Costa Rica?"
    )
    {
        var agent = TraceAgent.Create(configuration);

        var response = await agent.RunAsync(question);

        return new Answer(response.Text);
    }

    // ASP.NET Core returns the agent's answer in the JSON text property.
    internal record Answer(string Text);
}
