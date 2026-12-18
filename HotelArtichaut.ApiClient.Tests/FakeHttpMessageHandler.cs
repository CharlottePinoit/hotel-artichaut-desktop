using System.Net;
using System.Text;

namespace HotelArtichaut.ApiClient.Tests;

// Fake qui remplace l'appel réseau : il renvoie la réponse programmée par le test, sans contacter l'API
public class FakeHttpMessageHandler : HttpMessageHandler
{
    // Ce que le test programme : le code HTTP et le JSON à renvoyer
    public HttpStatusCode StatusCodeToReturn { get; set; } = HttpStatusCode.OK;
    public string JsonToReturn { get; set; } = "";

    // Les requêtes reçues, pour vérifier ce que la librairie a envoyé
    public List<HttpRequestMessage> ReceivedRequests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ReceivedRequests.Add(request);

        HttpResponseMessage response = new HttpResponseMessage(StatusCodeToReturn)
        {
            Content = new StringContent(JsonToReturn, Encoding.UTF8, "application/json")
        };
        return Task.FromResult(response);
    }
}