using System.Diagnostics;
using static EfDbTool.DbControl;

namespace EfDbTool
{
    internal class DbUpdate
    {
        public static bool UpdateDb(string? updateDbMsSqlConnectionString, bool isSilentMode)
        {
            try
            {
                if (string.IsNullOrEmpty(updateDbMsSqlConnectionString))
                {
                    HandleError(new Exception($"Update DB Connection string was not found"));
                }

                string command = $"ef database update";
                string arguments = string.Empty; // $"--connection {updateDbMsSqlConnectionString}";

                // Create process start info
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"{command} {arguments}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = "D:\\Develop\\CSharpProjects\\BetPortal\\MsSqlServerMigrationUpdate",
                };

                DisplayConsoleMsg($"Working Directory: {psi.WorkingDirectory}", ConsoleMessageType.Info);
                DisplayConsoleMsg($"Running command: {psi.FileName} {psi.Arguments}", ConsoleMessageType.Info);

                using (Process process = new Process())
                {
                    process.StartInfo = psi;
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            Console.WriteLine($"[OUTPUT] {e.Data}");
                        }
                    };

                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            Console.WriteLine($"[ERROR] {e.Data}");
                        }
                    };

                    // Start process and begin asynchronous read operations on output streams
                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    // Wait for the process to exit
                    process.WaitForExit();

                    // Output exit code
                    if (process.ExitCode == 0)
                    {
                        return true;
                    }
                    else
                    {
                        DbControl.HandleError(new Exception("DB Update Failed. An Error occurred."));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                DbControl.HandleError(ex);
                return false;
            }
        }
    }
}
