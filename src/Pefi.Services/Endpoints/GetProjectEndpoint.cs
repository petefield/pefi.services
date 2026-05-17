using Pefi.Services.Services;

namespace Pefi.Services.Endpoints;

public class GetProjectEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapGet("/projects/{project}", async (
            string project,
            IProjectStorageService storage) =>
        {
            var composeFile = storage.GetComposeFile(project);
            if (!File.Exists(composeFile))
                return Results.NotFound("No compose file found. This project was created externally.");

            var content = await File.ReadAllTextAsync(composeFile);
            return Results.Text(content, "text/yaml");
        });
    }
}
