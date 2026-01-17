using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

/// <summary>
/// WebAPIアプリケーションのエントリポイント
/// </summary>
public class Program
{
    /// <summary>
    /// アプリケーションのメインエントリポイント
    /// </summary>
    /// <param name="args">コマンドライン引数</param>
    public static void Main(string[] args)
    {
        SecureWebAPI.Run(args);
    }
}
