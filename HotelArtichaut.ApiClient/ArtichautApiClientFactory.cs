namespace HotelArtichaut.ApiClient;

/// <summary>
/// Fabrique de clients de l'API, réglés et prêts à l'emploi.
/// </summary>
public static class ArtichautApiClientFactory
{
    /// <summary>
    /// Prépare un client prêt à l'emploi pour l'adresse donnée.
    /// </summary>
    /// <param name="apiUrl">Adresse complète de l'API, en http ou https (ex. http://localhost:8081/).</param>
    /// <returns>Le client, ou <c>null</c> si l'adresse est incorrecte.</returns>
    public static ArtichautApiClient? Create(string apiUrl)
    {
        // Vérifie que l'adresse est complète et commence par http ou https.
        // TryCreate renvoie true si elle est correcte, et la range dans apiUri (out)
        bool isValidUrl = Uri.TryCreate(apiUrl, UriKind.Absolute, out Uri? apiUri)
                          && (apiUri.Scheme == "http" || apiUri.Scheme == "https");

        // si l'adresse n'est pas valide, on s'arrête ici
        if (!isValidUrl)
        {
            return null;
        }
        
        HttpClient httpClient = new HttpClient();

        // Début commun à toutes les requêtes : "healthz" devient http://localhost:8081/healthz
        httpClient.BaseAddress = apiUri;

        // Attente maximale d'une réponse (100 secondes par défaut, trop long pour l'accueil)
        httpClient.Timeout = TimeSpan.FromSeconds(10);

        // On donne le HttpClient réglé au client de l'API, et on renvoie le tout
        return new ArtichautApiClient(httpClient);
    }
}