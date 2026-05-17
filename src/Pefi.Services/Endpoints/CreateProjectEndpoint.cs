using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class CreateProjectEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapPost("/projects", async (
            HttpRequest request,
            string? project,
            IProjectStorageService storage,
            IDockerCommandService docker) =>
        {
            if (string.IsNullOrWhiteSpace(project))
                return Results.BadRequest("Project name is required.");

            var yaml = await new StreamReader(request.Body).ReadToEndAsync();
            var projectDir = storage.GetProjectDir(project);
            await File.WriteAllTextAsync(storage.GetComposeFile(project), yaml);

            var result = await docker.RunAsync($"compose -p {project} up -d", projectDir);

            return Results.Ok(new { result.ExitCode, result.Output, result.Error });
        });
    }
}
