using Domain.Exceptions;
using Newtonsoft.Json;
using System.Net;

namespace Infrastructure.Extensions;

public static class HttpClientExtensions
{
    public static async Task<TOut> PostWithoutContentAsync<TOut>(this HttpClient httpClient, string uri)
    {
        var requestContent = new HttpRequestMessage(HttpMethod.Post, uri);
        var response = await httpClient.SendAsync(requestContent);
        ThrowIfNotSuccessful(response);
        var responseBody = await response.Content.ReadAsStringAsync();
        var model = JsonConvert.DeserializeObject<TOut>(responseBody);
        return model;
    }

    private static void ThrowIfNotSuccessful(HttpResponseMessage message)
    {
        if (message.IsSuccessStatusCode) return;
        throw message.StatusCode switch
        {
            HttpStatusCode.BadRequest => new InvalidOperationException(message.ReasonPhrase),
            HttpStatusCode.Unauthorized => new UnauthorizedAccessException(message.ReasonPhrase),
            HttpStatusCode.NotFound => new NotFoundException(message.ReasonPhrase),
            _ => new Exception(message.ReasonPhrase)
        };
    }
}
