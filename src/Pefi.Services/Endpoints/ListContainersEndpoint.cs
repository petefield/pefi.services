using Docker.DotNet;
using Docker.DotNet.Models;

namespace Pefi.Services.Endpoints;

public class ListContainersEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapGet("/containers", async (IDockerClient docker) =>
        {
            var containers = await docker.Containers.ListContainersAsync(new ContainersListParameters
            {
                Filters = new Dictionary<string, IDictionary<string, bool>>
                {
                    ["status"] = new Dictionary<string, bool> { ["running"] = true }
                }
            });

            return containers.Select(c => new
            {
                c.ID,
                Name = c.Names.FirstOrDefault()?.TrimStart('/'),
                c.Image,
                c.State,
                c.Status,
                ComposeProject = c.Labels.TryGetValue("com.docker.compose.project", out var project) ? project : null,
                Ports = c.Ports.Select(p => new { p.PublicPort, p.PrivatePort, p.Type })
            });
        });
    }
}
