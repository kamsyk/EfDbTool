using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfDbTool.Utils
{
    internal class FileHelpers
    {
        // Prepend a single line to the file (creates file if missing).
        public static void PrependLine(string path, string line, Encoding? encoding = null)
        {
            encoding ??= new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // create temp file in same directory to avoid cross-volume move issues
            var tempPath = Path.Combine(dir ?? Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                using (var outFs = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(outFs, encoding))
                {
                    writer.WriteLine(line);
                    writer.Flush();

                    // append existing file content (if any)
                    if (File.Exists(path))
                    {
                        using var inFs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                        inFs.CopyTo(outFs);
                    }
                }

                // Replace original atomically when possible
                if (File.Exists(path))
                {
                    // File.Replace requires target exists; no backup file required here
                    File.Replace(tempPath, path, null);
                }
                else
                {
                    File.Move(tempPath, path);
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { /* swallow */ }
                }
            }
        }

        public static IEnumerable<string> FindFilesContaining(
            string rootDirectory,
            string searchText,
            string searchPattern = "*.*",
            StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (rootDirectory is null)
            {
                throw new ArgumentNullException(nameof(rootDirectory));
            }

            if (searchText is null)
            {
                throw new ArgumentNullException(nameof(searchText));
            }

            foreach (string filePath in Directory.EnumerateFiles(rootDirectory, searchPattern, SearchOption.AllDirectories))
            {
                string fileContent;
                try
                {
                    fileContent = File.ReadAllText(filePath);
                }
                catch (IOException)
                {
                    continue;
                }

                if (fileContent.IndexOf(searchText, comparison) >= 0)
                {
                    yield return filePath;
                }
            }
        }

        public static void ReplaceLine(string filePath, Func<string, bool> predicate, string newLine)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.", filePath);
            }

            string[] lines = File.ReadAllLines(filePath);
            bool changed = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (predicate(lines[i]))
                {
                    lines[i] = newLine;
                    changed = true;
                }
            }

            if (changed)
            {
                File.WriteAllLines(filePath, lines);
            }
        }
    }
}
