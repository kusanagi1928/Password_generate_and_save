using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace Password_generate_and_save
{
    internal static class SecureStorageManager
    {
        internal static async Task SaveAsync<T>(string key, T data)
        {
            string jsonString = JsonSerializer.Serialize(data);
            await SecureStorage.Default.SetAsync(key, jsonString);
        }

        internal static async Task<T?> LoadAsync<T>(string key)
        {
            string? jsonString = await SecureStorage.Default.GetAsync(key);

            if (string.IsNullOrEmpty(jsonString))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(jsonString);
        }
    }
}
