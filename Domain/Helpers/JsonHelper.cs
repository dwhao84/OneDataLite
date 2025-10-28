using System.Text.Json;

namespace Domain.Helpers;
/// <summary>
/// 統一使用JsonHelper，以便調整Json option or change another Json library.
/// </summary>
public class JsonHelper {

    // JsonSerializerOptions Desc. Moon@20240709
    // https://learn.microsoft.com/zh-tw/dotnet/api/system.text.json.jsonserializeroptions?view=net-8.0
    private static readonly JsonSerializerOptions s_serializeOptions = new() {
        WriteIndented = true //此會格式化json顯示，但會影響效能。
    };

    private static readonly JsonSerializerOptions s_deserializeOptions = new() {
        PropertyNameCaseInsensitive = true, //取得或設定值，指出屬性的名稱是否在還原序列化期間使用不區分大小寫的比較。 預設值是 false。
        PropertyNamingPolicy = null, //取得或設定用來指定的值，該值會指定在物件上將屬性的名稱轉換為另一個格式的原則，例如駝峰式大寫，或 null 以讓屬性名稱保持不變。
        AllowTrailingCommas = true //取得或設定值，指出在所要還原序列化的 JSON 承載內，是否允許 (並忽略) 物件或陣列中的 JSON 值清單結尾有額外逗號。
    };

    public static string Serialize(object value) => JsonSerializer.Serialize(value);

    public static TValue Deserialize<TValue>(string value) => JsonSerializer.Deserialize<TValue>(
            value,
            options: s_deserializeOptions
            );

}
