using SecureWebApi.Services;
using System.Net.Http.Headers;
using System.Text;

namespace SecureWebApi
{
    /// <summary>
    /// ベーシック認証を行うミドルウェア。
    /// リクエストのAuthorizationヘッダーを検証し、認証失敗時は401を返します。
    /// </summary>
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly UserStore _userStore;
        private const string Realm = "TestWebApi";

        /// <summary>
        /// <see cref="BasicAuthMiddleware"/> の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="next">次のミドルウェアへのデリゲート</param>
        /// <param name="userStore">ユーザー情報ストア</param>
        public BasicAuthMiddleware(RequestDelegate next, UserStore userStore)
        {
            // ミドルウェアの次の処理とユーザーストアを保存
            _next = next;
            _userStore = userStore;
        }

        /// <summary>
        /// ベーシック認証を検証し、認証成功時は次のミドルウェアへ処理を渡します。
        /// </summary>
        /// <param name="context">HTTPコンテキスト</param>
        public async Task InvokeAsync(HttpContext context)
        {
            // Authorizationヘッダーの存在チェック
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                // 認証情報がない場合はチャレンジを返す
                await Challenge(context);
                return;
            }

            // Authorizationヘッダーの解析と検証
            var authorizationHeader = context.Request.Headers.Authorization.ToString();
            if (string.IsNullOrEmpty(authorizationHeader))
            {
                // ヘッダーが空の場合もチャレンジを返す
                await Challenge(context);
                return;
            }

            // ベーシック認証スキームの確認
            var authHeader = AuthenticationHeaderValue.Parse(authorizationHeader);
            if (authHeader.Scheme != "Basic")
            {
                // ベーシック認証でない場合はチャレンジを返す
                await Challenge(context);
                return;
            }

            // ユーザー名とパスワードのデコードと検証
            var credentialBytes = Convert.FromBase64String(authHeader.Parameter ?? string.Empty);
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
            if (credentials.Length != 2 || !_userStore.Validate(credentials[0], credentials[1]))
            {
                // 認証失敗時はチャレンジを返す
                await Challenge(context);
                return;
            }

            // 認証成功時は次のミドルウェアへ処理を渡す
            await _next(context);
        }

        /// <summary>
        /// 認証失敗時に401レスポンスとWWW-Authenticateヘッダーを返します。
        /// </summary>
        /// <param name="context">HTTPコンテキスト</param>
        /// <returns>非同期タスク</returns>
        private static Task Challenge(HttpContext context)
        {
            context.Response.Headers["WWW-Authenticate"] = $"Basic realm=\"{Realm}\"";
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return context.Response.WriteAsync("Unauthorized");
        }
    }
}