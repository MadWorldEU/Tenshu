using System.Net;
using System.Text.Json;
using MadWorldEU.Tenshu.Emails;

namespace MadWorldEU.Tenshu.Services;

/// <summary>Calls the email registration endpoints of the API.</summary>
/// <remarks>
/// Every method throws an <see cref="HttpRequestException"/> when the API cannot be reached or returns an error.
/// For a 400 response its message is the API's validation message, such as "Email address is not valid.".
/// </remarks>
public sealed class MailService(IHttpClientFactory factory) : IMailService
{
    private const string EmailRegistrationsPath = "email-registrations";

    private readonly HttpClient _client =  factory.CreateClient(HttpClientTypes.AnonymousApi);

    /// <summary>Gets all email registrations of the current owner, sorted by company (<c>GET /email-registrations</c>).</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    public async Task<GetEmailRegistrationsByOwnerResponse> GetEmailRegistrations(CancellationToken cancellationToken = default)
    {
        using var response = await _client.GetAsync(EmailRegistrationsPath, cancellationToken);
        return await ReadResponse<GetEmailRegistrationsByOwnerResponse>(response, cancellationToken);
    }

    /// <summary>Adds an email registration for the current owner (<c>POST /email-registrations</c>).</summary>
    /// <param name="request">The company, email address and website to register.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The identifier of the new registration.</returns>
    public async Task<AddEmailRegistrationResponse> AddEmailRegistration(AddEmailRegistrationRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _client.PostAsJsonAsync(EmailRegistrationsPath, request, cancellationToken);
        return await ReadResponse<AddEmailRegistrationResponse>(response, cancellationToken);
    }

    /// <summary>Permanently deletes an email registration of the current owner (<c>DELETE /email-registrations/{id}</c>).</summary>
    /// <param name="id">The identifier of the registration.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns><c>true</c> when the registration was deleted; <c>false</c> when it did not exist (anymore).</returns>
    public async Task<bool> DeleteEmailRegistration(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _client.DeleteAsync($"{EmailRegistrationsPath}/{id}", cancellationToken);

        // 404 means the owner has no registration with this id, for example because it was already deleted.
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await ThrowIfFailed(response, cancellationToken);
        return true;
    }

    private static async Task<T> ReadResponse<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await ThrowIfFailed(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
               ?? throw new HttpRequestException("The API returned an empty response.", null, response.StatusCode);
    }

    private static async Task ThrowIfFailed(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var problem = await ReadProblem(response, cancellationToken);
        var message = problem?.Detail ?? $"The API returned {(int)response.StatusCode} {response.ReasonPhrase}.";
        throw new HttpRequestException(message, null, response.StatusCode);
    }

    // The API describes errors as problem details (RFC 9457); "detail" holds the validation message.
    private static async Task<Problem?> ReadProblem(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.Content.Headers.ContentType?.MediaType != "application/problem+json")
        {
            return null;
        }

        try
        {
            return await response.Content.ReadFromJsonAsync<Problem>(cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private sealed record Problem(string? Title, string? Detail);
}
