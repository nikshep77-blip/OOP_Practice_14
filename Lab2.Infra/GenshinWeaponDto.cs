using System.Text.Json.Serialization;

namespace Lab2.Infra;

public class GenshinWeaponDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    [JsonPropertyName("rarity")]
    public int Rarity { get; set; }

    [JsonPropertyName("baseAttack")]
    public int BaseAttack { get; set; }

    [JsonPropertyName("passiveName")]
    public string PassiveName { get; set; } = "";

    [JsonPropertyName("passiveDesc")]
    public string PassiveDescription { get; set; } = "";
}