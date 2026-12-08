using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Inttegro.Wallets;

[JsonConverter(typeof(Inttegro.WireEnumJsonConverter<Type>))]
public enum Type
{
    [EnumMember(Value = "mobile_money")]
    MobileMoney
}

public sealed class MobileMoney
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("account_number")]
    public string? AccountNumber { get; set; }

    [JsonPropertyName("network")]
    public string? Network { get; set; }
}

public sealed class Wallet
{
    [JsonPropertyName("type")]
    public Type Type { get; set; }

    [JsonPropertyName("mobile_money")]
    public MobileMoney? MobileMoney { get; set; }
}
