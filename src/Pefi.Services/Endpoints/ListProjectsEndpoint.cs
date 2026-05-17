using Docker.DotNet;
using Docker.DotNet.Models;

namespace Pefi.Services.Endpoints;

public class ListProjectsEndpoint : IEndpoint
{
    public void Map(WebApplication app)
    {
        app.MapGet("/projects", async (IDockerClient docker) =>
        {
            var containers = await docker.Containers.ListContainersAsync(new ContainersListParameters
            {
                All = true,
                Filters = new Dictionary<string, IDictionary<string, bool>>
                {
                    ["label"] = new Dictionary<string, bool> { ["com.docker.compose.project"] = true }
                }
            });

            return containers
                .GroupBy(c => c.Labels.TryGetValue("com.docker.compose.project", out var p) ? p : "unknown")
                .Select(g => new
                {
                    Project = g.Key,
                    Services = g.Select(c => new
                    {
                        Name = c.Labels.TryGetValue("com.docker.compose.service", out var svc) ? svc : c.Names.FirstOrDefault()?.TrimStart('/'),
                        c.Image,
                        c.State,
                        c.Status,
                        Ports = c.Ports.Select(p => new { p.PublicPort, p.PrivatePort, p.Type })
                    })
                });
        });
    }
}
