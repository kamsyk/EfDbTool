using EfDbTool.Utils;
using static EfDbTool.DbControl;

namespace EfDbTool
{
    internal class DbMigration
    {
        public static bool CreateMigrations(bool isSilentMode)
        {
            DisplayConsoleMsg("Create Migrations for Development MsSql ...", ConsoleMessageType.Info);

            return CreateMigration(isSilentMode);
        }

        private static bool CreateMigration(bool isSilentMode)
        {
            try
            {
                CopyFiles();

                string migrationFileName = MigrationFileName ?? $"Migration";
                migrationFileName = $"{migrationFileName}{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                int exitCode = ProcessHelpers.RunEfCommand(
                    MigrationProjectDirectory,
                    new[] { "ef", "migrations", "add", migrationFileName, "--output-dir", $"{MigrationProjectDirectory}\\Migrations" });
                if (exitCode != 0)
                {
                    throw new InvalidOperationException(
                        $"DB Migration failed. 'dotnet ef migrations add' exited with code {exitCode}. " +
                        $"Working directory: {MigrationProjectDirectory}. See the command output above for error details.");
                }

                if (MigrationProjectDirectory != null)
                {
                    string strMigrationName = migrationFileName;
                    string migrationFolder = Path.Combine(MigrationProjectDirectory, "Migrations");
                    CheckMigrationFile(strMigrationName, migrationFolder, isSilentMode);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                DbControl.HandleError(ex);
                return false;
            }
        }

        private static void CheckMigrationFile(string strMigrationName, string outputFolder, bool isSilentMode)
        {
            var files = Directory.GetFiles(outputFolder);
            string? migrationFilePath = null;
            foreach (var file in files)
            {
                if (file.Contains(strMigrationName))
                {
                    migrationFilePath = file;
                    break;
                }
            }

            if (migrationFilePath == null)
            {
                return;
            }

            var header = "#pragma warning disable SA1413 // Use trailing comma in multi-line initializers";
            Utils.FileHelpers.PrependLine(migrationFilePath, header);
            header = "#pragma warning disable SA1137 // ElementsShouldHaveTheSameIndentation";
            Utils.FileHelpers.PrependLine(migrationFilePath, header);

            string fileContent = File.ReadAllText(migrationFilePath);

            // Check Ups
            int iStartPos = fileContent.IndexOf("protected override void Up(MigrationBuilder migrationBuilder)");
            iStartPos = fileContent.IndexOf("{", iStartPos);
            int iEndPos = fileContent.IndexOf('}', iStartPos);
            string upContent = fileContent.Substring(iStartPos + 1, iEndPos - iStartPos - 1).Replace(Environment.NewLine, string.Empty).Trim();
            bool isUpBlank = upContent.Length == 0;

            // Check Downs
            iStartPos = fileContent.IndexOf("protected override void Down(MigrationBuilder migrationBuilder)");
            iStartPos = fileContent.IndexOf("{", iStartPos);
            iEndPos = fileContent.IndexOf('}', iStartPos);
            string downContent = fileContent.Substring(iStartPos + 1, iEndPos - iStartPos - 1).Replace(Environment.NewLine, string.Empty).Trim();
            bool isDownBlank = upContent.Length == 0;

            if (isUpBlank && isDownBlank)
            {
                bool isDeleteBlankMigration = isSilentMode;
                if (!isDeleteBlankMigration)
                {
                    string strMsg = $"DB Migration '{strMigrationName}' is blank and does not contain any DB Changes. Would you like to remove it?";
                    Dictionary<string, string> options = new Dictionary<string, string>
                    {
                        { YesKey.ToString(), "Yes" },
                        { NoKey.ToString(), "No" },
                    };
                    var result = ConsoleMenu.ShowMenu(strMsg, options);

                    isDeleteBlankMigration = result == YesKey.ToString();
                }

                if (isDeleteBlankMigration)
                {
                    foreach (var file in files)
                    {
                        if (file.Contains(strMigrationName))
                        {
                            File.Delete(file);
                        }
                    }

                    DisplayConsoleMsg($"{migrationFilePath} was deleted because (it was blank, it did not contain any migration data).", ConsoleMessageType.Info);
                }
            }
        }

        private static void CopyFiles()
        {
            if (DbControl.DbLayerDirectory != null && DbControl.MigrationProjectDirectory != null)
            {
                FileHelpers.FindFilesContaining(DbControl.DbLayerDirectory, "DbContext(", searchPattern: "*.cs").ToList().ForEach(file =>
                {
                    string fileName = Path.GetFileName(file);
                    string destFilePath = Path.Combine(DbControl.MigrationProjectDirectory, fileName);
                    File.Copy(file, destFilePath, true);

                    var namespaceName = MigrationProjectDirectory.Split(Path.DirectorySeparatorChar).LastOrDefault();
                    if (string.IsNullOrEmpty(namespaceName))
                    {
                        throw new Exception("Namespace name could not be determined from MigrationProjectDirectory.");
                    }

                    FileHelpers.ReplaceLine(
                            destFilePath,
                            line => line.StartsWith(
                                "namespace ", StringComparison.Ordinal), $"namespace {namespaceName}");
                });

                string targetFolder = Path.Combine(DbControl.MigrationProjectDirectory, "ModelConfigurations");
                if (Directory.Exists(targetFolder))
                {
                    DirectoryHelpers.DeleteDirectoryContents(targetFolder, true);
                }
                else
                {
                    Directory.CreateDirectory(targetFolder);
                }

                FileHelpers.FindFilesContaining(DbControl.DbLayerDirectory, "IEntityTypeConfiguration<", searchPattern: "*.cs").ToList().ForEach(file =>
                {
                    string fileName = Path.GetFileName(file);
                    string destFilePath = Path.Combine(targetFolder, fileName);
                    File.Copy(file, destFilePath, true);
                });
            }
        }
    }
}
