using System;
using System.Security.Cryptography;
using System.Text;

namespace TarefasDiariasPRO.Helpers
{
    public static class HashHelper
    {
        public static string GerarHash(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }
    }
}
