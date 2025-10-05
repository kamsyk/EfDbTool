var environmentName = "BetPortal.MsSql.Development";
////var environmentName = "BetPortal.MySql.Development";
string? parentEnvironmentName = null;

if (environmentName.Contains('.'))
{
    parentEnvironmentName = environmentName.Substring(0, environmentName.LastIndexOf('.'));
}

EfDbTool.DbControl.Run(environmentName, parentEnvironmentName);

Console.WriteLine("Press any case to close the window");
Console.Read();