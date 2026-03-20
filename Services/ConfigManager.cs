using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using LumenLabInstaller.Infrastructure;

namespace LumenLabInstaller.Services
{
    public class Config
    {
        [JsonPropertyName("version")]
        public string Version { get; set; } = "v0.0.0";
    }

    public static class ConfigManager
    {
        public static Config LoadConfig()
        {
            try
            {

                if (!File.Exists(AppPaths.ConfigFilePath))
                {
                    var defaultConfig = new Config();
                    SaveConfig(defaultConfig);
                    return defaultConfig;
                }

                var json = File.ReadAllText(AppPaths.ConfigFilePath);
                var config = JsonSerializer.Deserialize<Config>(json);

                if (string.IsNullOrWhiteSpace(config?.Version))
                {
                    throw new InvalidOperationException("Config version is missing or empty.");
                }

                return config;
            }
            catch (UnauthorizedAccessException)
            {
                Console.Error.WriteLine("Access to the config file is denied.");
                return new Config();
            }
            catch (JsonException)
            {
                Console.Error.WriteLine("Config file is corrupted. Creating a new default config.");
                var defaultConfig = new Config();
                SaveConfig(defaultConfig);
                return defaultConfig;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error reading config: {ex.Message}");
                return new Config();
            }
        }

        public static void SaveConfig(Config config)
        {
            try
            {
                var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(AppPaths.ConfigFilePath, json);
            }
            catch (UnauthorizedAccessException)
            {
                Console.Error.WriteLine("Cannot write config file, access denied.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error saving config: {ex.Message}");
            }
        }
    }
}
