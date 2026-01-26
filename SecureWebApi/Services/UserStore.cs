using SecureWebApi.Utils;
using System.Text.Json;

namespace SecureWebApi.Services
{
    /// <summary>
    /// ユーザー情報のストア。暗号化状態を判別し、未暗号化データは起動時に暗号化して保存します。
    /// users.jsonが存在しない場合はデフォルトユーザーでファイルを生成します。
    /// </summary>
    public class UserStore
    {
        private const string FilePath = "users.json";
        private readonly object _lock = new();

        /// <summary>
        /// ユーザー情報（暗号化状態を含む）
        /// </summary>
        public record User(string Username, string Password, bool IsEncrypted);

        private List<User> _users = new();

        /// <summary>
        /// UserStoreの新しいインスタンスを初期化し、未暗号化データがあれば暗号化して保存します。
        /// users.jsonが存在しない場合はデフォルトユーザーでファイルを生成します。
        /// </summary>
        public UserStore()
        {
            // users.jsonが無ければデフォルトユーザーで生成
            if (!File.Exists(FilePath))
            {
                var defaultUsers = new List<User>
                {
                    new User("admin", "adminpass", false),
                    new User("testuser", "testpass", false)
                };
                SaveUsersToFile(defaultUsers);
            }

            var users = LoadUsersFromFile();
            bool needsRewrite = false;

            // 未暗号化データがあれば暗号化して書き直す
            var updatedUsers = new List<User>();
            foreach (var user in users)
            {
                if (!user.IsEncrypted)
                {
                    updatedUsers.Add(new User(
                        CryptoUtil.Encrypt(user.Username),
                        CryptoUtil.Encrypt(user.Password),
                        true
                    ));
                    needsRewrite = true;
                }
                else
                {
                    updatedUsers.Add(user);
                }
            }

            if (needsRewrite)
            {
                SaveUsersToFile(updatedUsers);
            }

            _users = updatedUsers;
        }

        /// <summary>
        /// ファイルからユーザーリストを読み込みます。
        /// </summary>
        private List<User> LoadUsersFromFile()
        {
            if (!File.Exists(FilePath)) return new List<User>();
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        /// <summary>
        /// ユーザーリストをファイルに保存します。
        /// </summary>
        private void SaveUsersToFile(List<User> users)
        {
            var json = JsonSerializer.Serialize(users);
            File.WriteAllText(FilePath, json);
        }

        /// <summary>
        /// ユーザー情報を取得します。
        /// </summary>
        public List<User> LoadUsers()
        {
            lock (_lock)
            {
                return _users.ToList();
            }
        }

        /// <summary>
        /// ユーザー情報を保存します。
        /// </summary>
        public void SaveUsers(List<User> users)
        {
            lock (_lock)
            {
                SaveUsersToFile(users);
                _users = users.ToList();
            }
        }

        /// <summary>
        /// ユーザー認証を行います。
        /// </summary>
        public bool Validate(string username, string password)
        {
            lock (_lock)
            {
                return _users.Any(u =>
                    u.IsEncrypted
                        ? (CryptoUtil.Decrypt(u.Username) == username && CryptoUtil.Decrypt(u.Password) == password)
                        : (u.Username == username && u.Password == password)
                );
            }
        }

        /// <summary>
        /// 新しいユーザーを追加します（常に暗号化して保存）。
        /// </summary>
        public void AddUser(string username, string password)
        {
            lock (_lock)
            {
                var users = _users.ToList();
                users.Add(new User(
                    CryptoUtil.Encrypt(username),
                    CryptoUtil.Encrypt(password),
                    true
                ));
                SaveUsersToFile(users);
                _users = users;
            }
        }

        /// <summary>
        /// 指定したユーザー名が既に登録されているか判定します。
        /// </summary>
        /// <param name="username">ユーザー名</param>
        /// <returns>登録済みならtrue、未登録ならfalse</returns>
        public bool Exists(string username)
        {
            var encryptedUsername = CryptoUtil.Encrypt(username);
            return _users.Any(u => u.Username == encryptedUsername);
        }
    }
}