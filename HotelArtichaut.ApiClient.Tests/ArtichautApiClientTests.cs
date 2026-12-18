using System.Net;
using HotelArtichaut.ApiClient;

namespace HotelArtichaut.ApiClient.Tests;

[TestClass]
public class ArtichautApiClientTests
{
    // Crée un client branché sur le fake au lieu du réseau (injection de dépendance)
    private static ArtichautApiClient CreateClient(FakeHttpMessageHandler fake)
    {
        HttpClient httpClient = new HttpClient(fake);
        httpClient.BaseAddress = new Uri("http://localhost:8081/");
        return new ArtichautApiClient(httpClient);
    }

    [TestMethod]
    public async Task IsApiReadyAsync_ApiAnswersOk_ReturnsTrue()
    {
        // Préparer : le fake répondra 200
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler { StatusCodeToReturn = HttpStatusCode.OK };
        ArtichautApiClient client = CreateClient(fake);

        // Agir
        bool isReady = await client.IsApiReadyAsync();

        // Vérifier : la réponse, et la route appelée
        Assert.IsTrue(isReady);
        Assert.AreEqual("/healthz", fake.ReceivedRequests[0].RequestUri?.AbsolutePath);
    }

    [TestMethod]
    public async Task IsApiReadyAsync_ApiAnswersError_ReturnsFalse()
    {
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler { StatusCodeToReturn = HttpStatusCode.InternalServerError };
        ArtichautApiClient client = CreateClient(fake);

        bool isReady = await client.IsApiReadyAsync();

        Assert.IsFalse(isReady);
    }
}