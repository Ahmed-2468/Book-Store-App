namespace BookStoreApp.Extensions;

public static class HttpRequestExtensions
{
    public static string GetLang(this HttpRequest request)
    {
        var lang = request.Query["lang"].ToString();
        if (string.IsNullOrWhiteSpace(lang))
            lang = request.Headers.AcceptLanguage.ToString();

        return lang.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
    }
}
