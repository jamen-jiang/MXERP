using System.Text.Json;
using System.Text.Json.Serialization;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 字典键保持原样的 JSON 转换器
/// </summary>
/// <remarks>
/// 全局 MVC 配置了 DictionaryKeyPolicy = CamelCase, 但 dynamics 的键是业务类型值(如 Purchase),
/// 前端和导出按原值取列, 所以这里绕过命名策略。
/// </remarks>
public sealed class RawKeyDictionaryConverter : JsonConverter<Dictionary<string, double>>
{
    /// <inheritdoc />
    public override Dictionary<string, double> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("期望 JSON 对象");
        }

        Dictionary<string, double> result = [];
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return result;
            }

            string key = reader.GetString()!;
            reader.Read();
            result[key] = reader.TokenType == JsonTokenType.Null ? 0d : reader.GetDouble();
        }

        throw new JsonException("JSON 对象未正常结束");
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Dictionary<string, double> value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        foreach (KeyValuePair<string, double> pair in value)
        {
            writer.WritePropertyName(pair.Key);
            writer.WriteNumberValue(pair.Value);
        }

        writer.WriteEndObject();
    }
}
