using System.Diagnostics;
using static EfDbTool.DbControl;

namespace EfDbTool {
    internal class DbMigration {
        public static bool CreateMigrations(bool isSilentMode) {
            bool isOk = true;

            if (!string.IsNullOrEmpty(DevelopDbConnectionString)) {
                DisplayConsoleMsg("Create Migrations for Development MsSql ...", ConsoleMessageType.Info);

                isOk = CreateMigration(ConfigDbModelDirectory, isSilentMode);
                if (!isOk) {
                    DisplayConsoleMsg("MsSQL migration was not created. En error occurred!!!", ConsoleMessageType.Error);
                    return false;
                }
            }
            else
            {
                HandleError(new Exception($"{ConfigDbDevelopConnectionString} was not found"));
            }

                /*if (!string.IsNullOrEmpty(DbControl.TargetMsSqlConnectionString)) {
                    DbControl.DisplayConsoleMsg("Create Migrations for MsSql ...", ConsoleMessageType.Info);

                    isOk = CreateMigration("DbUpdateMsSql", isSilentMode);
                    if (!isOk) {
                        DbControl.DisplayConsoleMsg("MsSQL migration was not created. En error occurred!!!", ConsoleMessageType.Error);
                        return false;
                    }
                }

                if (!String.IsNullOrEmpty(DbControl.TargetMySqlConnectionString)) {
                    DbControl.DisplayConsoleMsg("Create Migrations for MySql ...", ConsoleMessageType.Info);
                    isOk = CreateMigration("DbUpdateMySql", isSilentMode);
                    if (!isOk) {
                        DbControl.DisplayConsoleMsg("MySQL migration was not created. En error occurred!!!", ConsoleMessageType.Error);
                        return false;
                    }
                }

                if (!String.IsNullOrEmpty(DbControl.TargetOracleConnectionString)) {
                    DbControl.DisplayConsoleMsg("Create Migrations for Oracle ...", ConsoleMessageType.Info);
                    isOk = CreateMigration(DbControl.ORACLE_FOLDER_NAME, isSilentMode);
                    if (!isOk) {
                        DbControl.DisplayConsoleMsg("Oracle migration was not created. En error occurred!!!", ConsoleMessageType.Error);
                        return false;
                    }
                }*/

                return true;
        }

        private static bool CreateMigration(string? projectDirectoryPath, bool isSilentMode) {
            try
            {
                string migrationFileName = $"{DbControl.MigrationFileName}{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                ////string? connectionStringSourceMsSqlWithQuotation = DbControl.GetConnectionStringWithQuotation(DbControl.SourceMsSqlConnectionString);
                string command = $"ef migrations add {migrationFileName}";
                string arguments = string.Empty; // $"--verbose";

                // Create process start info
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"{command} {arguments}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = projectDirectoryPath,
                };

                DbControl.DisplayConsoleMsg($"Working Directory: {psi.WorkingDirectory}", ConsoleMessageType.Info);
                DbControl.DisplayConsoleMsg($"Running command: {psi.FileName} {psi.Arguments}", ConsoleMessageType.Info);

                // Start the process
                using (Process process = new Process()) {
                    process.StartInfo = psi;
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data)) {
                            Console.WriteLine($"[OUTPUT] {e.Data}");
                        }
                    };

                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data)) {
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
                    if (process.ExitCode == 0) {
                        if (projectDirectoryPath != null) {
                            string strMigrationName = migrationFileName;
                            string migrationFolder = Path.Combine(projectDirectoryPath, "Migrations");
                            CheckMigrationFile(strMigrationName, migrationFolder, isSilentMode);
                            return true;
                        }
                    }
                }
                return false;
            } catch (Exception ex) {
                DbControl.HandleError(ex);
                return false;
            }
        }

        private static void CheckMigrationFile(string strMigrationName, string outputFolder, bool isSilentMode) {
            var files = Directory.GetFiles(outputFolder);
            string? migrationFilePath = null;
            foreach (var file in files) {
                if (file.Contains(strMigrationName))
                {
                    migrationFilePath = file;
                    break;
                }
            }

            if (migrationFilePath == null) {
                return;
            }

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

            if (isUpBlank && isDownBlank) {
                bool isDeleteBlankMigration = isSilentMode;
                if (!isDeleteBlankMigration) {
                    Console.WriteLine();
                    isDeleteBlankMigration = Confirmation("DB Migration {strMigrationName} is blank and does not contain any DB Changes. Would you like to remove it? ( y/n )");
                }
                if (isDeleteBlankMigration) {
                    foreach (var file in files) {
                        if (file.Contains(strMigrationName)) {
                            File.Delete(file);
                        }
                    }
                    Console.WriteLine();
                    Console.WriteLine($"{migrationFilePath} was deleted.");
                }
            }
        }
    }
}
