using PersonalCalendar.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace PersonalCalendar.Services
{
    public static class StorageService
    {
        private static readonly string Dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PersonalCalendar");
        private static readonly string FilePath = Path.Combine(Dir, "data.json");

        public static AppData Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new AppData();
                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<AppData>(json) ?? new AppData();
            }
            catch { return new AppData(); }
        }

        public static void Save(AppData data)
        {
            try
            {
                Directory.CreateDirectory(Dir);
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch { /* можно логировать */ }
        }
    }
}
