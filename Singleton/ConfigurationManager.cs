using System;
using System.Collections.Generic;
using System.IO;

namespace Module_5_Singleton
{
    public class ConfigurationManager
    {
        private static ConfigurationManager _instance;
        private static readonly object _lock = new object();

        private Dictionary<string, string> _settings;

        private ConfigurationManager()
        {
            _settings = new Dictionary<string, string>();
        }

        public static ConfigurationManager GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ConfigurationManager();
                    }
                }
            }
            return _instance;
        }

        public void SetSetting(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ пустой.");

            _settings[key] = value ?? "";
        }

        public string GetSetting(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ пустой.");

            if (!_settings.ContainsKey(key))
                throw new KeyNotFoundException("Настройка не найдена: " + key);

            return _settings[key];
        }

        public void SaveToFile(string path)
        {
            using (StreamWriter writer = new StreamWriter(path, false))
            {
                foreach (var pair in _settings)
                {
                    writer.WriteLine(pair.Key + "=" + pair.Value);
                }
            }
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден.");

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                int index = line.IndexOf('=');
                if (index <= 0) continue;

                string key = line.Substring(0, index).Trim();
                string value = line.Substring(index + 1).Trim();

                _settings[key] = value;
            }
        }
    }
}