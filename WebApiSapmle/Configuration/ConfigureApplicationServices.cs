using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace WebApiSample.Configuration; 
public static class ConfigureApplicationServices {
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment env) {
        #region 請先看使用說明，再開始修改。 MoonFeng @ 2021/9/10 00:11
        /*  ASP.NET DI 容器提供三種選項：
            Singleton 整個 Process 只建立一個 Instance，任何時候都共用它。
            Scoped 在網頁 Request 處理過程(指接到瀏覽器請求到回傳結果前的執行期間)共用一個 Instance。
            Transient 每次要求元件時就建立一個新的，永不共用。
            REF: https://blog.darkthread.net/blog/aspnet-core-di-notes/

            How to Read configuration
            REF: https://medium.com/@dozieogbo/a-better-way-to-inject-appsettings-in-asp-net-core-96be36ffa22b

            MoonFeng @ 2021/8/4
        */

        /*  configure strongly typed settings object
            IOptions<T> same for the lifetime of the application
            IOptionsSnapshot<T> same for request lifetime.
            IOptionsMonitor<T> real time. be careful, it will a heavy cost for access physical storage.
            REF https://medium.com/@kmar.ayush/eli5-ioptions-vs-ioptionssnaphot-vs-ioptionsmonitor-fab1d7e26a75
            MoonFeng @ 2021/8/13 15:23
        */

        /*  AddDbContext VS AddDbContextPool
            REF : https://stackoverflow.com/questions/48443567/adddbcontext-or-adddbcontextpool
            https://docs.microsoft.com/en-us/ef/core/what-is-new/ef-core-2.0/#dbcontext-pooling
            MoonFeng @ 2021/9/8 15:38
        */

        /*  configure DI for application services sample
        
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddSingleton<IUriComposer>(new UriComposer(configuration.Get<CatalogSettings>()));
            services.AddScoped(typeof(IAppLogger<>), typeof(LoggerAdapter<>));
            services.AddTransient<IEmailSender, EmailSender>();
        */

        #endregion

        #region Add Infra service
        // Add Redis
        //services.AddStackExchangeRedisCache(options => {
        //    options.config = $"{config["Redis:Uri"]},password={config["Redis:Password"]},{config["Redis:Options"]}";
        //    options.InstanceName = config["Redis:InstanceName"];
        //});

        // httpClients
        ////ServiceClient
        //services.AddHttpClient<ServiceClient>()
        //Ignore SSL check
        //.ConfigurePrimaryHttpMessageHandler(h => {
        //     var handler = new HttpClientHandler {
        //         ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        //     };
        //     return handler;
        // });

        //Add Dbs
        services.AddScoped(m => new HelloDb(
            configuration.GetConnectionString(DatabaseConnectionNames.HelloDb.ToString())
            ));

        #endregion

        #region Add Domain service

        #endregion

        #region Add Application service

        #endregion

        #region Configure Service
        /// JsonSerializerOptions Desc. Moon@20240709
        /// https://learn.microsoft.com/zh-tw/dotnet/api/system.text.json.jsonserializeroptions?view=net-8.0
        services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options => {
            options.JsonSerializerOptions.PropertyNamingPolicy = null;
            //options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        services.Configure<IISServerOptions>(options => {
            options.MaxRequestBodySize = long.MaxValue;
        });

        services.Configure<KestrelServerOptions>(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue; // if don't set default value is: 30 MB
        });
        #endregion

        return services;
    }
}
