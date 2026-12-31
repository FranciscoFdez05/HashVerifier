using System.Diagnostics;

namespace HashVerifier.App;

/// <summary>Replaces the running application with a downloaded version.</summary>
internal static class AppUpdater
{
    private static readonly string ExecutablePath = Environment.ProcessPath!;
    private static readonly string OldExecutablePath = ExecutablePath + ".old";
    private static readonly string InstallerFolder = Path.Combine(Path.GetTempPath(), "HashVerifier-update");

    /// <summary>Whether the application was installed with the setup program, which leaves its uninstaller next to it.</summary>
    public static bool IsInstalled { get; } = File.Exists(Path.Combine(AppContext.BaseDirectory, "unins000.exe"));

    /// <summary>Only the published single-file executable can be replaced, not a development build.</summary>
    public static bool CanUpdate { get; } = !File.Exists(Path.Combine(AppContext.BaseDirectory, "HashVerifier.dll"));

    /// <summary>Returns where to download the update. The portable version uses its own folder, so that the
    /// final replacement is a rename and a read-only folder fails before downloading anything.</summary>
    public static string PrepareDownloadPath(string assetName)
    {
        if (!IsInstalled)
        {
            return ExecutablePath + ".new";
        }

        Directory.CreateDirectory(InstallerFolder);
        return Path.Combine(InstallerFolder, assetName);
    }

    /// <summary>Starts the installer, or replaces the portable executable and starts the new one.
    /// The caller must close the application immediately afterwards.</summary>
    public static void Apply(string downloadedPath)
    {
        if (IsInstalled)
        {
            // /RELAUNCH is handled by installer/HashVerifier.iss.
            Process.Start(new ProcessStartInfo(downloadedPath, "/SP- /SILENT /NORESTART /RELAUNCH=1") { UseShellExecute = true })?.Dispose();
            return;
        }

        // Windows does not allow overwriting a running executable, but it does allow renaming it.
        File.Move(ExecutablePath, OldExecutablePath, overwrite: true);
        try
        {
            File.Move(downloadedPath, ExecutablePath);
            Process.Start(new ProcessStartInfo(ExecutablePath) { UseShellExecute = false })?.Dispose();
        }
        catch
        {
            File.Move(OldExecutablePath, ExecutablePath, overwrite: true);
            throw;
        }
    }

    /// <summary>Deletes what a previous update left behind, waiting for the old version to close.</summary>
    public static async Task CleanUpAsync()
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            try
            {
                File.Delete(OldExecutablePath);
                if (Directory.Exists(InstallerFolder))
                {
                    Directory.Delete(InstallerFolder, recursive: true);
                }

                return;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Still in use. If it never becomes free, the next start tries again.
                await Task.Delay(1000);
            }
        }
    }
}
