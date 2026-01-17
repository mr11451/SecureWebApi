using System.Net.Http.Headers;
using System.Text;

public class BasicAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly UserStore _userStore;
    private const string Realm = "TestWebApi";

    public BasicAuthMiddleware(RequestDelegate next, UserStore userStore)
    {
        _next = next;
        _userStore = userStore;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.ContainsKey("Authorization"))
        {
            await Challenge(context);
            return;
        }

        var authHeader = AuthenticationHeaderValue.Parse(context.Request.Headers["Authorization"]);
        if (authHeader.Scheme != "Basic")
        {
            await Challenge(context);
            return;
        }

        var credentialBytes = Convert.FromBase64String(authHeader.Parameter ?? string.Empty);
        var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
        if (credentials.Length != 2 || !_userStore.Validate(credentials[0], credentials[1]))
        {
            await Challenge(context);
            return;
        }

        await _next(context);
    }

    private static Task Challenge(HttpContext context)
    {
        context.Response.Headers["WWW-Authenticate"] = $"Basic realm=\"{Realm}\"";
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return context.Response.WriteAsync("Unauthorized");
    }
}