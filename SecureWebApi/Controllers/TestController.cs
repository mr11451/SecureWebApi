using Microsoft.AspNetCore.Mvc;

namespace SecureWebApi.Controllers
{
    /// <summary>
    /// テスト用APIコントローラ
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// ベーシック認証のテスト用エンドポイント
        /// </summary>
        /// <returns>認証成功メッセージ</returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "Basic認証成功" });
        }
    }
}