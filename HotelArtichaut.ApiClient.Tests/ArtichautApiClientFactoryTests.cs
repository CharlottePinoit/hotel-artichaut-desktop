using HotelArtichaut.ApiClient;

namespace HotelArtichaut.ApiClient.Tests;

[TestClass]
public class ArtichautApiClientFactoryTests
{
    [TestMethod]
    public void Create_ValidUrl_ReturnsClient()
    {
        // Agir
        ArtichautApiClient? client = ArtichautApiClientFactory.Create("http://localhost:8081/");

        // Vérifier
        Assert.IsNotNull(client);
    }

    [TestMethod]
    public void Create_PortOnly_ReturnsNull()
    {
        ArtichautApiClient? client = ArtichautApiClientFactory.Create("8082");

        Assert.IsNull(client);
    }

    [TestMethod]
    public void Create_MissingScheme_ReturnsNull()
    {
        // Sans http://, C# prendrait « localhost » pour le début de l'adresse
        ArtichautApiClient? client = ArtichautApiClientFactory.Create("localhost:8082");

        Assert.IsNull(client);
    }
}