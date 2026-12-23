using System.Net;
using System.Text;

namespace HotelArtichaut.Desktop.Tests;

// Fake qui remplace le réseau : renvoie la réponse programmée par le test, ou simule une panne
public class FakeHttpMessageHandler : HttpMessageHandler
{
    public HttpStatusCode StatusCodeToReturn { get; set; } = HttpStatusCode.OK;
    public string JsonToReturn { get; set; } = "";

    // Si renseignée, l'appel échoue avec cette exception (ex. serveur injoignable)
    public Exception? ExceptionToThrow { get; set; }

    // Nombre d'appels reçus : permet de vérifier que l'API n'a PAS été appelée
    public int RequestCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestCount++;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        HttpResponseMessage response = new HttpResponseMessage(StatusCodeToReturn)
        {
            Content = new StringContent(JsonToReturn, Encoding.UTF8, "application/json")
        };
        return Task.FromResult(response);
    }
}