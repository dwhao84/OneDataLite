using System.Security.Cryptography;
using System.Text;

namespace Domain.Helpers;

public class CryptoHelper {
    private static Random _random = new();

    /// <summary>
    /// REF: https://stackoverflow.com/questions/1344221/how-can-i-generate-random-alphanumeric-strings
    /// (Note: The use of the Random class makes this unsuitable for anything security related, such as creating passwords or tokens. Use the RNGCryptoServiceProvider class if you need a strong random number generator.)
    /// </summary>
    /// <param name="length"></param>
    /// <returns></returns>
    public static string RandomString(int length) {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
          .Select(s => s[_random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// check MMDDmmToken
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public static bool IsBadMMDDmmToken(string token) {
        // Check parameters
        //token ??= ""; for c#8.0
        token = token ?? "";

        // Initial variables
        var nowDTM = DateTime.UtcNow;
        var nowToken = $"{nowDTM:MMddmm}";
        var lastToken = $"{nowDTM.AddMinutes(-1):MMddmm}";

        // Biz
        var result = token.Equals(nowToken) || token.Equals(lastToken);

        // Result
        return !result;
    }

    /// <summary>
    /// Get MMDDmmToken
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public static string GetMMDDmmToken() {
        // Initial variables
        var nowDTM = DateTime.UtcNow;

        // Biz

        // Result
        return $"{nowDTM:MMddmm}";
    }

    #region
    // REF: https://learn.microsoft.com/zh-tw/dotnet/api/system.security.cryptography.hashalgorithm.computehash?view=net-8.0

    /// <summary>
    /// ☆☆☆☆ String code is Unicode(UTF-16LE)for windows/mssql default coding ☆☆☆☆☆
    /// SAMPLE
    /// 1.C# Hello World! = E63BA1FD6D43904697343A373ECFB93457121E4B2C51AF97278C431E8EC85545
    /// 2.MSSQL SELECT CONVERT(NVARCHAR(MAX), HASHBYTES('SHA2_256', N'Hello World!'), 2);
    /// 3.sha256 online tool https://emn178.github.io/online-tools/sha256.html
    /// 4.C# online https://www.programiz.com/csharp-programming/online-compiler/ 
    /// </summary>
    /// <param name="input">Unicode(UTF-16LE) format</param>
    /// <returns></returns>
    public static string GetSha256Hash(string input) {
        // Convert the input string to a byte array and compute the hash.
        byte[] data = SHA256.HashData(Encoding.Unicode.GetBytes(input));

        // Create a new Stringbuilder to collect the bytes
        // and create a string.
        var sBuilder = new StringBuilder();

        // Loop through each byte of the hashed data
        // and format each one as a hexadecimal string.
        for (int i = 0; i < data.Length; i++) {
            sBuilder.Append(data[i].ToString("X2"));
        }

        // Return the hexadecimal string.
        return sBuilder.ToString();
    }

    /// <summary>
    /// Verify a hash against a string. OrdinalIgnoreCase!
    /// </summary>
    /// <param name="input"></param>
    /// <param name="hash"></param>
    /// <returns></returns>
    public static bool VerifySha256Hash(string input, string hash) {

        // Hash the input.
        var hashOfInput = GetSha256Hash(input);

        // Create a StringComparer an compare the hashes.
        StringComparer comparer = StringComparer.OrdinalIgnoreCase;

        return comparer.Compare(hashOfInput, hash) == 0;
    }
    #endregion
}

