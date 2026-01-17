using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;
using System.Management;
using System.Runtime.Versioning;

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

        app.UseMiddleware<BasicAuthMiddleware>();

        app.MapControllers();
        app.UseHttpsRedirection();

        app.Run();
    }

    /// <summary>
    /// Visual Studioから実行されているか判定します。
    /// </summary>
    /// <returns>Visual Studioから実行されていればtrue</returns>
    private static bool IsRunningInVisualStudio()
    {
        // Visual Studioのデバッグ環境では "VisualStudio" という環境変数が設定される場合がある
        // またはプロセス名で判定
        var parentProcess = GetParentProcess();
        if (parentProcess != null && parentProcess.ProcessName.Contains("VsDebugConsole"))
        {
            return true;
        }
        return Environment.GetEnvironmentVariables().Contains("VisualStudio");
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