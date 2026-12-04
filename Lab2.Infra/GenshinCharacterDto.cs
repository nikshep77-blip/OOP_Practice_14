using System;
using System.Text.Json.Serialization;

namespace Lab2.Infra;

public class GenshinCharacterDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("vision")]
    public string Vision { get; set; } = "";

    [JsonPropertyName("weapon")]
    public string Weapon { get; set; } = "";

    [JsonPropertyName("nation")]
    public string Nation { get; set; } = "";

    [JsonPropertyName("rarity")]
    public int Rarity { get; set; }

    [JsonPropertyName("skillTalents")]
    public GenshinSkillDto[] Skills { get; set; }
        = Array.Empty<GenshinSkillDto>();
}

public class GenshinSkillDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";
}