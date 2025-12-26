using EfDbTool;

if (args.Length > 1)
{
    Console.WriteLine($"Arguments passed: {string.Join(", ", args)}");

    var environmentNameParam = args[0];
    var actionParam = args[1];
    DbControl.ActionType actionType = actionParam.ToLower() switch
    {
        "migrations" => DbControl.ActionType.Migration,
        "update" => DbControl.ActionType.Update,
        _ => DbControl.ActionType.None,
    };

    string? parentEnvironmentNameParam = null;
    if (environmentNameParam.Contains('.'))
    {
        parentEnvironmentNameParam = environmentNameParam.Substring(0, environmentNameParam.LastIndexOf('.'));
        EfDbTool.DbControl.Run(environmentNameParam, parentEnvironmentNameParam, actionType, true);
    }
    else
    {
        Console.WriteLine("Parent environment name could not be determined from the environment name.");
    }

    Console.WriteLine("Press any case to close the window");
    Console.Read();
    Environment.Exit(0);
}

const string msSqlEnv = "BetPortal.MsSql.Development";
const string mySqlEnv = "BetPortal.MySql.Development";
const ConsoleKey msSqlKey = ConsoleKey.S;
const ConsoleKey mySqlKey = ConsoleKey.M;
const ConsoleKey quitKey = ConsoleKey.Q;

string strMsg = $"Select the database type to use:";
Dictionary<string, string> options = new Dictionary<string, string>
                    {
                        { msSqlKey.ToString(), "MsSQL" },
                        { mySqlKey.ToString(), "MySQL" },
                        { quitKey.ToString(), "Exit" },
                    };
var result = ConsoleMenu.ShowMenu(strMsg, options);

var environmentName = result switch
{
    var r when r == msSqlKey.ToString() => msSqlEnv,
    var r when r == mySqlKey.ToString() => mySqlEnv,
    var e when e == quitKey.ToString() => null,
    _ => throw new InvalidOperationException("Invalid selection"),
};

if (environmentName == null)
{
    Environment.Exit(0);
}

string? parentEnvironmentName = null;

if (environmentName.Contains('.'))
{
    parentEnvironmentName = environmentName.Substring(0, environmentName.LastIndexOf('.'));
}

EfDbTool.DbControl.Run(environmentName, parentEnvironmentName);

Console.WriteLine("Press any case to close the window");
Console.Read();