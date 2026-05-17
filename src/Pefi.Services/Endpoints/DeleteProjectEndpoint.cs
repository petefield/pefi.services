using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class DeleteProjectEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapDelete("/projects/{project}", async (
            string project,
            IProjectStorageService storage,
            IDockerCommandService docker) =>
        {
            var projectDir = storage.GetProjectDir(project);
            var result = await docker.RunAsync($"compose -p {project} down --rmi all --volumes", projectDir);

            if (Directory.Exists(projectDir))
                Directory.Delete(projectDir, true);

            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });
    }
}
