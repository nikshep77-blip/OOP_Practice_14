using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Lab2.Infra;
using Xunit;

public class GenshinApiTests
{
    [Fact]
    public async Task GetCharacters_ReturnsCharacterList()
    {
        var handler = new FakeHttpHandler();
        var httpClient = new HttpClient(handler);
        var api = new GenshinApiClient(httpClient);

        var characters = await api.GetCharactersAsync();

        Assert.Contains("amber", characters);
        Assert.Contains("lisa", characters);
    }

    [Fact]
    public async Task GetWeapons_ReturnsWeaponList()
    {
        var handler = new FakeHttpHandler();
        var httpClient = new HttpClient(handler);
        var api = new GenshinApiClient(httpClient);

        var weapons = await api.GetWeaponsAsync();

        Assert.Contains("dull-blade", weapons);
        Assert.Contains("silver-sword", weapons);
    }

    [Fact]
    public async Task GetCharacter_ReturnsCharacterDetails()
    {
        var handler = new FakeHttpHandler();
        var httpClient = new HttpClient(handler);
        var api = new GenshinApiClient(httpClient);

        var character = await api.GetCharacterAsync("amber");

        Assert.Equal("Amber", character.Name);
        Assert.Equal("Pyro", character.Vision);
        Assert.Equal(4, character.Rarity);
        Assert.NotEmpty(character.Skills);
    }

        [Fact]
    public async Task GetWeapon_ReturnsWeaponDetails()
    {
        // Arrange
        var handler = new FakeHttpHandler();
        var httpClient = new HttpClient(handler);
        var apiClient = new GenshinApiClient(httpClient);

        // Act
        var weapon = await apiClient.GetWeaponAsync("dull-blade");

        // Assert
        Assert.Equal("Dull Blade", weapon.Name);
        Assert.Equal("Sword", weapon.Type);
        Assert.Equal(1, weapon.Rarity);
        Assert.Equal(23, weapon.BaseAttack);
    }
    private class FakeHttpHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string json = request.RequestUri?.AbsolutePath switch
            {
                "/repos/genshindev/api/contents/assets/data/characters"
                    => "[{\"name\":\"amber\",\"type\":\"dir\"},{\"name\":\"lisa\",\"type\":\"dir\"}]",

                "/repos/genshindev/api/contents/assets/data/weapons"
                    => "[{\"name\":\"dull-blade\",\"type\":\"dir\"},{\"name\":\"silver-sword\",\"type\":\"dir\"}]",

                "/genshindev/api/master/assets/data/characters/amber/en.json"
                    => """
                    {
                        "name": "Amber",
                        "vision": "Pyro",
                        "rarity": 4,
                        "description": "An energetic character",
                        "weapon": "Bow",
                        "nation": "Mondstadt",
                        "skillTalents": [
                            {
                                "name": "Sharpshooter",
                                "description": "Normal Attack"
                            }
                        ]
                    }
                    """,
"/genshindev/api/master/assets/data/weapons/dull-blade/en.json" => """
{
    "name": "Dull Blade",
    "type": "Sword",
    "rarity": 1,
    "baseAttack": 23
}
""",

                _ => "[]"
            };

            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                });
        }
    }
}