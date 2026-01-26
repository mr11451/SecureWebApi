using SecureWebApi.Services;
using System.Diagnostics;
using System.Management;
using System.Runtime.Versioning;

namespace SecureWebApi
{
    /// <summary>
    /// WebAPIのセットアップと起動処理を担当するクラス
    /// </summary>
    public static class SecureWebAPI
    {
        /// <summary>
        /// WebAPIのセットアップと起動
        /// </summary>
        /// <param name="args">コマンドライン引数</param>
        public static void Run(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
#if false
            // ここでKestrelの証明書設定を追加
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(5001, listenOptions =>
                {
                    // 証明書ファイルとパスワードを指定（例: pfxファイルをプロジェクト直下に配置）
                    listenOptions.UseHttps("devcert.pfx", "パスワード");
                });
            });
#endif
            builder.Services.AddSingleton<UserStore>();
            builder.Services.AddControllers();

            // Swaggerサービスの追加（常時登録）
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                var xmlPath = Path.Combine(AppContext.BaseDirectory, "Dokument.xml");
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });

            var app = builder.Build();

            // 実行時の環境でSwaggerミドルウェアを切り替え
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<BasicAuthMiddleware>(); // ベーシック認証ミドルウェアの追加

            app.MapControllers();       // コントローラのルーティング設定
            app.UseHttpsRedirection();  // HTTPSリダイレクトの有効化

            app.Run();
        }

        /// <summary>
        /// 親プロセスを取得します。
        /// </summary>
        [SupportedOSPlatform("windows")]
        private static Process? GetParentProcess()
        {
            try
            {
                using var currentProcess = Process.GetCurrentProcess();
                var parentId = 0;
                using (var searcher = new ManagementObjectSearcher(
                    "SELECT ParentProcessId FROM Win32_Process WHERE ProcessId = " + currentProcess.Id))
                {
                    foreach (var obj in searcher.Get())
                    {
                        parentId = Convert.ToInt32(obj["ParentProcessId"]);
                    }
                }
                return parentId > 0 ? Process.GetProcessById(parentId) : null;
            }
            catch
            {
                return null;
            }
        }
    }
}