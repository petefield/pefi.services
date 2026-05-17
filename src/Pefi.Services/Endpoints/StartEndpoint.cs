using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class StartEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapPost("/projects/{project}/start", async (
            string project,
            IDockerCommandService docker) =>
        {
            var result = await docker.RunAsync($"compose -p {project} start");
            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });

        app.MapPost("/projects/{project}/services/{service}/start", async (
            string project,
            string service,
            IDockerCommandService docker) =>
        {
            var result = await docker.RunAsync($"compose -p {project} start {service}");
            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });
    }
}
