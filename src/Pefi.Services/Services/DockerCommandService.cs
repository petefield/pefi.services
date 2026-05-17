namespace Pefi.Services.Services;

public class DockerCommandResult
{
    public int ExitCode { get; init; }
    public string Output { get; init; } = "";
    public string Error { get; init; } = "";
}

public interface IDockerCommandService
{
    Task<DockerCommandResult> RunAsync(string arguments, string? workingDirectory = null);
}

public class DockerCommandService : IDockerCommandService
{
    public async Task<DockerCommandResult> RunAsync(string arguments, string? workingDirectory = null)
    {
        var process = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "docker",
                Arguments = arguments,
                WorkingDirectory = workingDirectory ?? "",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            }
        };
        process.Start();
        var stdout = await process.StandardOutput.ReadToEndAsync();
        var stderr = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return new DockerCommandResult
        {
            ExitCode = process.ExitCode,
            Output = stdout,
            Error = stderr
        };
    }
}
