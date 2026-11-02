using System.Diagnostics;
using static EfDbTool.DbControl;

namespace EfDbTool.Utils
{
    internal static class ProcessHelpers
    {
        public static int RunEfCommand(string? workingDirectory, IEnumerable<string> arguments, string? connectionString = null)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workingDirectory,
            };

            foreach (string argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            startInfo.ArgumentList.Add("--verbose");

            string Redact(string text)
            {
                if (string.IsNullOrEmpty(connectionString))
                {
                    return text;
                }

                return text.Replace(connectionString.Replace("\"", "\\\""), "***", StringComparison.Ordinal)
                    .Replace(connectionString, "***", StringComparison.Ordinal);
            }

            DisplayConsoleMsg($"Working Directory: {startInfo.WorkingDirectory}", ConsoleMessageType.Info);
            string displayCommand = string.Join(" ", startInfo.ArgumentList.Select(argument => $"\"{Redact(argument)}\""));
            DisplayConsoleMsg($"Running command: {startInfo.FileName} {displayCommand}", ConsoleMessageType.Info);

            object outputLock = new object();
            void DisplayOutput(string? text, ConsoleMessageType messageType)
            {
                if (!string.IsNullOrEmpty(text))
                {
                    lock (outputLock)
                    {
                        DisplayConsoleMsg(Redact(text), messageType);
                    }
                }
            }

            using var process = new Process { StartInfo = startInfo };
            process.OutputDataReceived += (sender, e) => DisplayOutput(e.Data, ConsoleMessageType.Output);
            process.ErrorDataReceived += (sender, e) => DisplayOutput(e.Data, ConsoleMessageType.Error);
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            return process.ExitCode;
        }
    }
}
