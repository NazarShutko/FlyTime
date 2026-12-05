using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace FlyTime
{
    // Безпечне читання JSON-списків. Пошкоджений файл не стирається мовчки:
    // його переносять у «*.broken», а користувача попереджають про це один раз.
    internal static class SafeJson
    {
        public static List<T> LoadList<T>(string path, JsonSerializerOptions options)
        {
            if (!File.Exists(path)) return new List<T>();
            try
            {
                return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? new List<T>();
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
            {
                Quarantine(path);
                return new List<T>();
            }
        }

        private static void Quarantine(string path)
        {
            string broken = path + ".broken";
            try
            {
                File.Move(path, broken, true);
                MessageBox.Show("Файл даних пошкоджено: " + Path.GetFileName(path) + Environment.NewLine +
                                "Його збережено як " + broken + ", програма продовжить із порожніми даними.",
                                "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                // якщо перенести файл неможливо, програма просто працює з порожнім списком
            }
        }
    }
}
