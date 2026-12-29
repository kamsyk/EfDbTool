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

            startInfo.ArgumentList.Add("--prefix-output");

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
                    var (message, type) = ParseEfOutput(text, messageType);
                    lock (outputLock)
                    {
                        DisplayConsoleMsg(Redact(message), type);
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

        /// <summary>
        /// Maps the severity prefix written by 'dotnet ef --prefix-output' to a console message type.
        /// EF writes informational messages to stderr, so the stream alone does not indicate an error.
        /// Lines without a known prefix keep the default type of their stream.
        /// </summary>
        private static (string Message, ConsoleMessageType Type) ParseEfOutput(string text, ConsoleMessageType defaultType)
        {
            int separatorIndex = text.IndexOf(':');
            if (separatorIndex < 0)
            {
                return (text, defaultType);
            }

            string message = text.Substring(separatorIndex + 1).TrimStart();
            return text.Substring(0, separatorIndex) switch
            {
                "error" => (message, ConsoleMessageType.Error),
                "warn" => ($"Warning: {message}", ConsoleMessageType.Output),
                "info" => (message, ConsoleMessageType.Info),
                "data" or "verbose" => (message, ConsoleMessageType.Output),
                _ => (text, defaultType),
            };
        }
    }
}
