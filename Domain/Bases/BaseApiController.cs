using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;


namespace Domain.Bases;

[ApiController]
[Produces("application/json")]
[Route("api/[controller]")]
public abstract class BaseApiController<T> : ControllerBase where T : BaseApiController<T> {
#nullable enable
    private ILogger<T>? _logger;
    private IConfiguration? _config;
#nullable disable

    protected ILogger<T> Logger => _logger ??= HttpContext.RequestServices.GetRequiredService<ILogger<T>>();
    protected IConfiguration Config => _config ??= HttpContext.RequestServices.GetRequiredService<IConfiguration>();

    public string RemoteIpAddress {
        get {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"];
            else
                return HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
        }
    }

    public string RemoteUserAgent {
        get {
            if (Request.Headers.ContainsKey("User-Agent"))
                return Request.Headers["User-Agent"];
            else
                return null;
        }
    }

    /// <summary>
    /// Should with JWT and Rdies.
    /// </summary>
    //public SessionUserInfo CurrentSessionUserInfo {
    //    get {
    //        return (SessionUserInfo)Request.HttpContext.Items[SessionUserHelper.GetSessionUserInfoDefineString];
    //    }
    //}

}

