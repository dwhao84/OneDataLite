namespace WebApiSample.Controllers;

public class HelloController(
        HelloDb helloDb
        ) : BaseApiController<HelloController> {
    private readonly HelloDb _helloDb = helloDb;

    /// <summary>
    /// Get appSettings parts
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    /// {
    ///   "token": "MMddmm"
    /// }
    ///
    /// </remarks>
    /// <param name="request"></param>
    /// <returns>Return appSettings parts</returns>
    [AllowAnonymous]
    [HttpPost("V1/GetAppInfo")]
    public ActionResult GetAppInfo(GetAppInfoRequest request) {
        // Check parameters
        if (CryptoHelper.IsBadMMDDmmToken(request.Token))
            return BadRequest(FormatResultModel<dynamic>.Failure(
                "Bad Token",
                new {
                    YourIp = RemoteIpAddress,
                    YourUserAgent = RemoteUserAgent,
                    ServerDTM = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss.fff}"
                }));

        // Initial variables

        // Biz

        // Result
        return Ok(FormatResultModel<dynamic>.Success(
            new {
                Appinfo = AppinfoHelper.GetAppInfo(Config),
                ServerDT = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss.fff}",
            }
            ));
    }

    /// <summary>
    /// Get server time
    /// </summary>
    /// <remarks>
    /// Get current server date and time
    /// </remarks>
    /// <returns>Return server time information</returns>
    [AllowAnonymous]
    [HttpGet("V1/GetTime")]
    public ActionResult GetTime() {
        // Check parameters

        // Initial variables

        // Biz

        // Result
        return Ok(FormatResultModel<dynamic>.Success(
            new {
                ServerDateTime = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss.fff}",
                ServerDate = $"{DateTime.Now:yyyy/MM/dd}",
                ServerTime = $"{DateTime.Now:HH:mm:ss.fff}",
                UnixTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds(),
                UnixTimestampMs = DateTimeOffset.Now.ToUnixTimeMilliseconds()
            }
            ));
    }


    #region DB Sample
    /// <summary>
    /// Get Db by Sql
    /// </summary>
    /// <remarks>
    /// </remarks>
    /// <returns>Return Hello list</returns>
    [AllowAnonymous]
    [HttpGet("V1/GetDbBySqlAsync")]
    public async Task<ActionResult> GetDbBySqlAsync() {
        // Check parameters

        // Initial variables
        string sql =
            @"SELECT * 
                    FROM Hello
                   ORDER BY 1";

        // Biz
        var result = await _helloDb.Connection.QueryAsync(sql);

        // Result
        return Ok(FormatResultModel<dynamic>.Success(
            result
            ));
    }

    /// <summary>
    /// Get Db by Sp
    /// </summary>
    /// <remarks>
    /// { "Id": 3 }
    /// </remarks>
    /// <returns>Return Hello list</returns>
    [AllowAnonymous]
    [HttpPost("V1/GetDbBySpAsync")]
    public async Task<ActionResult> GetDbBySpAsync(GetDbBySpAsyncRequest request) {
        // Check parameters

        // Initial variables
        var paramList = new DynamicParameters();
        paramList.Add("@Id", request.Id);
        paramList.Add("@OutMsg", "", dbType: DbType.String, direction: ParameterDirection.Output);

        string sql = @"[uspHello_GetById]";

        // Biz
        var result = await _helloDb.Connection.QueryAsync(
            sql,
            paramList,
            commandType: CommandType.StoredProcedure
            //, commandTimeout: 180 //執行太久的SQL，可在此調整
            );

        // Result
        return Ok(FormatResultModel<dynamic>.Success(
            new {
                result,
                msg = paramList.Get<string>("@OutMsg")
            }
            ));
    }

    #endregion
}
