using Docker.DotNet;
using Microsoft.AspNetCore.Components.WebAssembly.Server;
using Pefi.Services.Endpoints;
using Pefi.Services.Services;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IDockerClient>(_ =>
    new DockerClientConfiguration(new Uri("unix:///var/run/docker.sock")).CreateClient());
builder.Services.AddSingleton<IDockerCommandService, DockerCommandService>();
builder.Services.AddSingleton<IProjectStorageService, ProjectStorageService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Pefi Services"));
    app.UseWebAssemblyDebugging();
}

app.MapStaticAssets();

// SPA fallback: serve index.html with fingerprint placeholders resolved
async Task ServeIndexHtml(HttpContext context)
{
    var env = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
    var fileInfo = env.WebRootFileProvider.GetFileInfo("index.html");
    if (!fileInfo.Exists) { context.Response.StatusCode = 404; return; }

    using var stream = fileInfo.CreateReadStream();
    using var reader = new StreamReader(stream);
    var html = await reader.ReadToEndAsync();

    var webRoot = env.WebRootPath;
    html = Regex.Replace(html, @"([""'])([^""']*?)#\[\.{fingerprint}\](\.[^""']+)\1", match =>
    {
        var quote = match.Groups[1].Value;
        var basePath = match.Groups[2].Value;
        var ext = match.Groups[3].Value;
        var dir = Path.GetDirectoryName(Path.Combine(webRoot, basePath)) ?? webRoot;
        var fileName = Path.GetFileName(basePath);
        if (Directory.Exists(dir))
        {
            var found = Directory.GetFiles(dir, $"{fileName}.*{ext}").FirstOrDefault()
                     ?? Directory.GetFiles(dir, $"{fileName}{ext}").FirstOrDefault();
            if (found != null)
                return $"{quote}{Path.GetRelativePath(webRoot, found)}{quote}";
        }
        return $"{quote}{basePath}{ext}{quote}";
    });

    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync(html);
}

app.MapGet("/portal", ServeIndexHtml);
app.MapGet("/portal/{*path:nonfile}", ServeIndexHtml);

var endpoints = new IEndpoint[]
{
    new ListProjectsEndpoint(),
    new CreateProjectEndpoint(),
    new GetProjectEndpoint(),
    new UpdateProjectEndpoint(),
    new DeleteProjectEndpoint(),
    new StartEndpoint(),
    new StopEndpoint(),
    new RestartEndpoint(),
    new ListContainersEndpoint(),
};

foreach (var endpoint in endpoints)
    endpoint.Map(app);

app.Run();
