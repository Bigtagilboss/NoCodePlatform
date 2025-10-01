using System.Diagnostics;
using System.Reflection;

namespace SharedClassLibrary.AppModels;

public static class Servers
{    
    public static string ThisApplication =>
        Assembly.GetEntryAssembly()?.GetName().Name ??
        Process.GetCurrentProcess().ProcessName ??
        "UnknownApp";        

    public const string IndentityService = "Identity";
    public static string IdentityUrl => GetIdentityUrl();
    public static string DatabaseServer => GetDataBaseServer();

    public static string? deploymentMode => Environment.GetEnvironmentVariable("DEPLOYMENT_MODE") ?? "Local";
    public static string? target => Environment.GetEnvironmentVariable("DEPLOYMENT_TARGET")  ?? "Dev";

    public static string DataBaseProguctive => Environment.GetEnvironmentVariable("DB_HOST_PROD") ?? "mes-db-p1";
    public static string DataBaseDevelop => Environment.GetEnvironmentVariable("DB_HOST_DEV") ?? "mes-db-d1";
    public static string ApplicationProguctive => Environment.GetEnvironmentVariable("APP_SERVER_PROD") ?? "localhost";
    public static string ApplicationDevelop => Environment.GetEnvironmentVariable("APP_SERVER_DEV") ?? "localhost";

    public static string GetDataBaseServer() => target switch
    {
        "Prod" => DataBaseProguctive,
        "Dev" => DataBaseDevelop,
        _ => throw new Exception("Unknown DEPLOYMENT_TARGET")
    };

    public static string GetApplicationBaseHost() => target switch
    {
        "Prod" => $"http://{ApplicationProguctive}",
        "Dev" => $"http://{ApplicationDevelop}",
        _ => throw new Exception("Unknown DEPLOYMENT_TARGET")
    };

    public static string GetIdentityUrl() =>
        Environment.GetEnvironmentVariable("IDENTITY_URL") ??
        (deploymentMode == "Docker"
            ? "http://admin_identity:5000/"
            : $"{GetApplicationBaseHost()}:5016/"); 
}