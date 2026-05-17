using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class RestartEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapPost("/projects/{project}/restart", async (
            string project,
            IProjectStorageService storage,
            IDockerCommandService docker) =>
        {
            var projectDir = storage.GetProjectDir(project);

            await docker.RunAsync($"compose -p {project} down", projectDir);

            await docker.RunAsync($"compose -p {project} pull", projectDir);

            var result = await docker.RunAsync($"compose -p {project} up -d", projectDir);

            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });
    }
}
