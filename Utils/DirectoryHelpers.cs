using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfDbTool.Utils
{
    internal static class DirectoryHelpers
    {
        public static void CopyDirectory(string sourceDirPath, string destinationDirPath, bool overwrite = true)
        {
            if (string.IsNullOrEmpty(sourceDirPath))
            {
                throw new ArgumentNullException(nameof(sourceDirPath));
            }

            if (string.IsNullOrEmpty(destinationDirPath))
            {
                throw new ArgumentNullException(nameof(destinationDirPath));
            }

            if (!Directory.Exists(sourceDirPath))
            {
                throw new DirectoryNotFoundException($"Source directory does not exist: {sourceDirPath}");
            }

            Directory.CreateDirectory(destinationDirPath);

            foreach (string filePath in Directory.GetFiles(sourceDirPath))
            {
                string fileName = Path.GetFileName(filePath);
                string destFilePath = Path.Combine(destinationDirPath, fileName);
                File.Copy(filePath, destFilePath, overwrite);
            }

            foreach (string subDirPath in Directory.GetDirectories(sourceDirPath))
            {
                string subDirName = Path.GetFileName(subDirPath);
                string destSubDirPath = Path.Combine(destinationDirPath, subDirName);
                CopyDirectory(subDirPath, destSubDirPath, overwrite);
            }
        }

        public static void DeleteDirectoryContents(string directoryPath, bool recursive = true)
        {
            if (string.IsNullOrEmpty(directoryPath))
            {
                throw new ArgumentNullException(nameof(directoryPath));
            }

            if (!Directory.Exists(directoryPath))
            {
                return;
            }

            // Delete files
            foreach (string filePath in Directory.GetFiles(directoryPath))
            {
                File.SetAttributes(filePath, FileAttributes.Normal);
                File.Delete(filePath);
            }

            // Delete subdirectories
            if (recursive)
            {
                foreach (string subDir in Directory.GetDirectories(directoryPath))
                {
                    Directory.Delete(subDir, true);
                }
            }
        }
    }
}
