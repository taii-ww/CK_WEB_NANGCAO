using System.Net.Http.Headers;

namespace SpaceBook.Web.Helpers;

public static class HttpClientExtensions
{
    public static void AddJwtToken(this HttpClient client, ISession session)
    {
        var token = session.GetString("JwtToken");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}