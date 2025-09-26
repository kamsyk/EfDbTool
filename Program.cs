var environmentName = "BetPortal.Development";
string? parentEnvironmentName = null;

if (environmentName.Contains('.'))
{
    parentEnvironmentName = environmentName.Split('.')[0];
}

EfDbTool.DbControl.Run(environmentName, parentEnvironmentName);

Console.WriteLine("Press any case to close the window");
Console.Read();