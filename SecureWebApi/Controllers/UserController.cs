using Microsoft.AspNetCore.Mvc;
using SecureWebApi.Services;

namespace SecureWebApi.Controllers
{
    /// <summary>
    /// ユーザー管理用APIコントローラ
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserStore _userStore;

        /// <summary>
        /// UserControllerの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="userStore">ユーザー情報ストア</param>
        public UserController(UserStore userStore)
        {
            _userStore = userStore;
        }

        /// <summary>
        /// 新規ユーザーを登録します。
        /// </summary>
        /// <param name="request">ユーザー名とパスワード</param>
        /// <returns>登録結果</returns>
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("ユーザー名とパスワードは必須です");

            // 既存ユーザー名の重複チェック
            if (_userStore.Exists(request.Username))
                return Conflict("このユーザー名は既に登録されています");

            _userStore.AddUser(request.Username, request.Password);
            return Ok("ユーザー登録完了");
        }

        /// <summary>
        /// ユーザー登録リクエスト
        /// </summary>
        public class RegisterRequest
        {
            /// <summary>ユーザー名</summary>
            public string Username { get; set; } = string.Empty;
            /// <summary>パスワード</summary>
            public string Password { get; set; } = string.Empty;
        }
    }
}