using EfDbTool.Utils;
using static EfDbTool.DbControl;

namespace EfDbTool
{
    internal class DbUpdate
    {
        public static bool UpdateDb(string? updateDbConnectionString, bool isSilentMode)
        {
            try
            {
                if (string.IsNullOrEmpty(updateDbConnectionString))
                {
                    throw new InvalidOperationException("Update DB Connection string was not found.");
                }

                int exitCode = ProcessHelpers.RunEfCommand(
                    MigrationProjectDirectory,
                    new[] { "ef", "database", "update", "--connection", updateDbConnectionString },
                    updateDbConnectionString);
                if (exitCode != 0)
                {
                    throw new InvalidOperationException(
                        $"DB Update failed. 'dotnet ef database update' exited with code {exitCode}. " +
                        $"Working directory: {MigrationProjectDirectory}. See the command output above for error details.");
                }

                return true;
            }
            catch (Exception ex)
            {
                DbControl.HandleError(ex);
                return false;
            }
        }
    }
}
