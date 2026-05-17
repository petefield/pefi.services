namespace Pefi.Services.Services;

public interface IProjectStorageService
{
    string GetProjectDir(string project);
    string GetComposeFile(string project);
}

public class ProjectStorageService : IProjectStorageService
{
    private readonly string _dataRoot;

    public ProjectStorageService()
    {
        _dataRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".pefi", "projects");
        Directory.CreateDirectory(_dataRoot);
    }

    public string GetProjectDir(string project)
    {
        var dir = Path.Combine(_dataRoot, project);
        Directory.CreateDirectory(dir);
        return dir;
    }

    public string GetComposeFile(string project) =>
        Path.Combine(GetProjectDir(project), "docker-compose.yml");
}
