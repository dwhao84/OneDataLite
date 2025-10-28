using Microsoft.Extensions.Configuration;

namespace Domain.Helpers;

public class AppinfoHelper {
    public static dynamic GetAppInfo(IConfiguration config) => new {
        Name = config["AppInfo:Name"],
        Version = config["AppInfo:Version"],
        AppSetting = config["AppInfo:AppSetting"]
    };

    public static dynamic GetServiceClientSetting(IConfiguration config, string serviceName) {
        return new {
            Url = config[$"{serviceName}:Url"],
            UserAgent = config[$"{serviceName}:UserAgent"],
            Timeout = config[$"{serviceName}:Timeout"],
            HadSecret = !string.IsNullOrEmpty(config[$"{serviceName}:AccessTokenSecret"])
        };
    }
}