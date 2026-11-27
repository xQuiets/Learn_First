using System.Security.Cryptography;
using System.Text;
using LearnEmployees.Data;
using LearnEmployees.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;

namespace LearnEmployees.Services
{
    public class AuthService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;//для каждого запроса отдельное подключение к бд
        private readonly ProtectedLocalStorage _localStorage;//сохраняет и шифрует сессию

        public AuthService(IDbContextFactory<AppDbContext> contextFactory, ProtectedLocalStorage localStorage)
        {
            _contextFactory = contextFactory;
            _localStorage = localStorage;
        }//конструтор где хранятся данные

        public string GetHash(string password)//метод хеширования
        {
            using var sha256 = SHA256.Create();//создается объект алгоритма 
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));//строка в байты и запись в sha256
            return Convert.ToHexString(bytes).ToLower();//числа в строку из букв и цифр и строчные
        }

        public async Task<UserSystem?> AuthenticateAsync(string login, string password)//контр. на вход
        {
            using var context = await _contextFactory.CreateDbContextAsync();//подкл. к бд и хеширов.
            var hash = GetHash(password);

            var user = await context.UserSystems //ищет первую подход. строчку с значениями
                .FirstOrDefaultAsync(u => u.Login == login && u.PasswordHash == hash);

            if (user != null) 
            {
                // Сохраняем в LocalStorage (данные не пропадут при закрытии браузера)
                await _localStorage.SetAsync("CurrentUser", user);
                return user;
            }
            return null;
        }

        public async Task<UserSystem?> GetCurrentUserAsync()//чьи данные показывать
        {
            var result = await _localStorage.GetAsync<UserSystem>("CurrentUser");//найти запись с ключ CU, расшифров. и вернуть в объект usersystem
            return result.Success ? result.Value : null;
        }

        public async Task LogoutAsync()
        {
            await _localStorage.DeleteAsync("CurrentUser");//удалить запись с ключом
        }
    }
}