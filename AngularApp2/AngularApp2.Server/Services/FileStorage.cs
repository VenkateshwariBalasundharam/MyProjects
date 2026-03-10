namespace AngularApp2.Server.Services;

public class FileStorage
{
    private readonly IWebHostEnvironment _env;

    public FileStorage(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string BaseDir => Path.Combine(_env.ContentRootPath, "Uploads");
    public string IncomingDir => Path.Combine(BaseDir, "Incoming");
    public string SuccessDir => Path.Combine(BaseDir, "Success");
    public string ErrorDir => Path.Combine(BaseDir, "Error");

    public void EnsureDirs()
    {
        Directory.CreateDirectory(IncomingDir);
        Directory.CreateDirectory(SuccessDir);
        Directory.CreateDirectory(ErrorDir);
    }

    public async Task<string> SaveIncomingAsync(IFormFile file)
    {
        EnsureDirs();

        var safeName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(IncomingDir, safeName);

        using var fs = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(fs);

        return fullPath;
    }

    public string MoveTo(string fullPath, bool success)
    {
        EnsureDirs();

        var destDir = success ? SuccessDir : ErrorDir;
        var destPath = Path.Combine(destDir, Path.GetFileName(fullPath));

        if (File.Exists(destPath))
            File.Delete(destPath);

        File.Move(fullPath, destPath);
        return destPath;
    }
}