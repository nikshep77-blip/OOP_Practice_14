using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lab2.Infra;

public class GenshinApiClient
{
    private readonly HttpClient _httpClient;

    private const string BaseUrl =
        "https://api.github.com/repos/genshindev/api/contents/assets/data/";

    private const string RawUrl =
        "https://raw.githubusercontent.com/genshindev/api/master/assets/data/";

    public GenshinApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;

        if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
        {
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "OOP-Practice-7");
        }
    }

    public async Task<string[]> GetCharactersAsync()
    {
        return await GetListAsync("characters");
    }

    public async Task<string[]> GetWeaponsAsync()
    {
        return await GetListAsync("weapons");
    }

    public async Task<GenshinCharacterDto> GetCharacterAsync(string id)
    {
        var json = await _httpClient.GetStringAsync(
            RawUrl + "characters/" + Uri.EscapeDataString(id) + "/en.json");

        return JsonSerializer.Deserialize<GenshinCharacterDto>(json)
            ?? throw new InvalidOperationException(
                "Character not found");
    }
    public async Task<GenshinWeaponDto> GetWeaponAsync(string id)
    {
        var json = await _httpClient.GetStringAsync(
            RawUrl + "weapons/" +
            Uri.EscapeDataString(id) + "/en.json");

        return JsonSerializer.Deserialize<GenshinWeaponDto>(json)
            ?? throw new InvalidOperationException("Weapon not found");
    }
    private async Task<string[]> GetListAsync(string endpoint)
    {
        var json = await _httpClient.GetStringAsync(
            BaseUrl + endpoint);

        using var document = JsonDocument.Parse(json);

        return document.RootElement
            .EnumerateArray()
            .Where(item => item.GetProperty("type").GetString() == "dir")
            .Select(item => item.GetProperty("name").GetString()!)
            .ToArray();
    }
}