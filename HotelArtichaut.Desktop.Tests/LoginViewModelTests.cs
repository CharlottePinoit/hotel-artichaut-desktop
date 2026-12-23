using System.Net;
using HotelArtichaut.ApiClient;
using HotelArtichaut.Desktop.ViewModels;

namespace HotelArtichaut.Desktop.Tests;

[TestClass]
public class LoginViewModelTests
{
    // Client de l'API branché sur le fake au lieu du réseau
    private static ArtichautApiClient CreateClient(FakeHttpMessageHandler fake)
    {
        HttpClient httpClient = new HttpClient(fake) { BaseAddress = new Uri("http://localhost:8081/") };
        return new ArtichautApiClient(httpClient);
    }

    [TestMethod]
    public async Task Login_EmptyFields_ShowsErrorWithoutCallingApi()
    {
        // Préparer
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler();
        bool hasNavigated = false;
        LoginViewModel viewModel = new LoginViewModel(CreateClient(fake), () => hasNavigated = true);

        // Agir
        await viewModel.LoginCommand.ExecuteAsync(null);

        // Vérifier
        Assert.AreEqual("Merci de saisir votre email et votre mot de passe.", viewModel.ErrorMessage);
        Assert.AreEqual(0, fake.RequestCount);
        Assert.IsFalse(hasNavigated);
    }

    [TestMethod]
    public async Task Login_InvalidEmail_ShowsErrorWithoutCallingApi()
    {
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler();
        LoginViewModel viewModel = new LoginViewModel(CreateClient(fake), () => { })
        {
            Email = "abc",
            Password = "secret"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.AreEqual("L'adresse email est incorrecte. Exemple : nom@domaine.fr", viewModel.ErrorMessage);
        Assert.AreEqual(0, fake.RequestCount);
    }

    [TestMethod]
    public async Task Login_ApiUnreachable_ShowsServerErrorAndClearsPassword()
    {
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler { ExceptionToThrow = new HttpRequestException() };
        LoginViewModel viewModel = new LoginViewModel(CreateClient(fake), () => { })
        {
            Email = "julie.martin@example.com",
            Password = "secret"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.AreEqual("Serveur injoignable : vérifiez la connexion puis réessayez.", viewModel.ErrorMessage);
        Assert.AreEqual(string.Empty, viewModel.Password);
    }

    [TestMethod]
    public async Task Login_WrongCredentials_ShowsVagueErrorAndStaysOnPage()
    {
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler { StatusCodeToReturn = HttpStatusCode.Unauthorized };
        bool hasNavigated = false;
        LoginViewModel viewModel = new LoginViewModel(CreateClient(fake), () => hasNavigated = true)
        {
            Email = "julie.martin@example.com",
            Password = "wrong"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.AreEqual("Email ou mot de passe incorrect.", viewModel.ErrorMessage);
        Assert.IsFalse(hasNavigated);
    }

    [TestMethod]
    public async Task Login_ValidCredentials_NavigatesToApplication()
    {
        FakeHttpMessageHandler fake = new FakeHttpMessageHandler { JsonToReturn = """{"accessToken":"fake-token"}""" };
        bool hasNavigated = false;
        LoginViewModel viewModel = new LoginViewModel(CreateClient(fake), () => hasNavigated = true)
        {
            Email = "julie.martin@example.com",
            Password = "secret"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.IsTrue(hasNavigated);
        Assert.IsNull(viewModel.ErrorMessage);
    }

    [TestMethod]
    public async Task Login_NoApiClient_ShowsConfigurationError()
    {
        LoginViewModel viewModel = new LoginViewModel(null, () => { })
        {
            Email = "julie.martin@example.com",
            Password = "secret"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.AreEqual("Adresse de l'API incorrecte : vérifiez la variable ARTICHAUT_API_URL.", viewModel.ErrorMessage);
    }
}