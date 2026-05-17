using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class StopEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapPost("/projects/{project}/stop", async (
            string project,
            IDockerCommandService docker) =>
        {
            var result = await docker.RunAsync($"compose -p {project} stop");
            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });

        app.MapPost("/projects/{project}/services/{service}/stop", async (
            string project,
            string service,
            IDockerCommandService docker) =>
        {
            var result = await docker.RunAsync($"compose -p {project} stop {service}");
            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });
    }
}
