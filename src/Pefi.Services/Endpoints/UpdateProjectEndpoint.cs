using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class UpdateProjectEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapPut("/projects/{project}", async (
            HttpRequest request,
            string project,
            IProjectStorageService storage,
            IDockerCommandService docker) =>
        {
            var yaml = await new StreamReader(request.Body).ReadToEndAsync();
            var projectDir = storage.GetProjectDir(project);

            await docker.RunAsync($"compose -p {project} down", projectDir);

            await File.WriteAllTextAsync(storage.GetComposeFile(project), yaml);

            var result = await docker.RunAsync($"compose -p {project} up -d", projectDir);

            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });
    }
}
