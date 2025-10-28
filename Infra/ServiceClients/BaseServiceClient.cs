using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Domain.Helpers;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Infra.ServiceClients;
public class HttpResult<T> {
    public bool IsSuccessStatusCode;
    public HttpStatusCode StatusCode;
    public T Body;
    public dynamic Errors;
}
public class BaseServiceClient {
    protected readonly string _name;
    protected readonly HttpClient _httpClient;

    #region private functions
    private StringContent ToJson(object obj) {
        return new StringContent(JsonHelper.Serialize(obj), Encoding.UTF8, "application/json");
    }

    private static T FromHttpResponseMessage<T>(HttpResponseMessage result) {
        var resultStr = result.Content.ReadAsStringAsync().Result;

        return string.IsNullOrWhiteSpace(resultStr)
            ? default
            : JsonHelper.Deserialize<T>(resultStr);
    }

    private static async Task<T> FromHttpResponseMessageAsync<T>(HttpResponseMessage result) {
        var resultStr = await result.Content.ReadAsStringAsync();

        return string.IsNullOrWhiteSpace(resultStr)
            ? default
            : JsonHelper.Deserialize<T>(resultStr);
    }
    #endregion

    public BaseServiceClient(HttpClient client, IConfiguration config, string name) {
        _httpClient = client;
        _name = name;

        //Uri
        string baseAddress = config[$"{_name}:Url"];
        if (string.IsNullOrEmpty(baseAddress))
            throw new KeyNotFoundException($"Service client [{_name}] settings not found! Check AppSettings.json");

        _httpClient.BaseAddress = new Uri(baseAddress);
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

        //User Agent
        string userAgent = config[$"AppInfo:Name"];
        if (string.IsNullOrEmpty(userAgent))
            userAgent = "Undefine";
        _httpClient.DefaultRequestHeaders.Add("User-Agent", userAgent);

        //Timeout
        if (!short.TryParse(config[$"{_name}:Timeout"], out short timeout))
            timeout = 180;
        _httpClient.Timeout = TimeSpan.FromSeconds(timeout);

    }

    private static HttpResult<T> FormatHttpResponse<T>(HttpResponseMessage response) {
        HttpResult<T> result = new() {
            IsSuccessStatusCode = response.IsSuccessStatusCode,
            StatusCode = response.StatusCode
        };

        if (response.IsSuccessStatusCode) {
            result.Body = FromHttpResponseMessage<T>(response);
        } else {
            result.Errors = new {
                response.StatusCode,
                response.ReasonPhrase,
                ServerMessage = FromHttpResponseMessage<T>(response)
            };
        }
        return result;
    }

    public HttpResult<T> HttpGet<T>(string uri) where T : class {
        var response = _httpClient.GetAsync(uri).Result;

        return FormatHttpResponse<T>(response);
    }

    public async Task<HttpResult<T>> HttpGetAsync<T>(string uri) where T : class {
        var response = await _httpClient.GetAsync(uri);

        return FormatHttpResponse<T>(response);
    }

    public HttpResult<T> HttpPost<T>(string uri, object dataToSend) where T : class {
        var content = ToJson(dataToSend);
        var response = _httpClient.PostAsync(uri, content).Result;

        return FormatHttpResponse<T>(response);
    }
    public async Task<HttpResult<T>> HttpPostAsync<T>(string uri, object dataToSend) where T : class {
        var content = ToJson(dataToSend);
        var response = await _httpClient.PostAsync(uri, content);

        return FormatHttpResponse<T>(response);
    }

}
