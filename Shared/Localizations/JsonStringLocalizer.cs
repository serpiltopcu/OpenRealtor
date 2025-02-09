using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

namespace Shared.Localizations;

public class JsonStringLocalizer : IStringLocalizer
{
    private readonly IDistributedCache _cache;
    private readonly JsonSerializer _serializer = new();

    public JsonStringLocalizer(IDistributedCache cache)
    {
        _cache = cache;
    }

    public JsonStringLocalizer()
    {

    }

    public LocalizedString this[string name]
    {
        get
        {
            string value = GetString(name);
            return new LocalizedString(name, value ?? name, value == null);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var actualValue = this[name];
            return !actualValue.ResourceNotFound
                ? new LocalizedString(name, string.Format(actualValue.Value, arguments), false)
                : actualValue;
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        string filePath = $"Resources/{Thread.CurrentThread.CurrentCulture.Name}.json";
        Stream str = null;
        try
        {
            str = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read);
            using var sReader = new StreamReader(str);
            using var reader = new JsonTextReader(sReader);
            while (reader.Read())
            {
                if (reader.TokenType != JsonToken.PropertyName)
                    continue;
                string key = (string)reader.Value;
                reader.Read();
                string value = _serializer.Deserialize<string>(reader);
                yield return new LocalizedString(key, value, false);
            }
        }
        finally
        {
            str?.Dispose();
        }

    }

    public IStringLocalizer WithCulture(CultureInfo culture)
    {
        throw new System.NotImplementedException();
    }

    private string GetString(string key)
    {
        FilePathInfo filePath = GetFullPath();
        if (File.Exists(filePath.FullFilePath))
        {          
            string cacheKey = $"locale_{Thread.CurrentThread.CurrentCulture.Name}_{key}";
            string cacheValue = _cache.GetString(cacheKey);
            if (!string.IsNullOrEmpty(cacheValue)) return cacheValue;
            string result = GetValueFromJSON(key, Path.GetFullPath(filePath.RelativeFilePath));
            if (!string.IsNullOrEmpty(result)) _cache.SetString(cacheKey, result);
            return result;
        }

        return default;
    }

    public string GetStringJson(string key)
    {
        FilePathInfo filePath = GetFullPath();
        if (File.Exists(filePath.FullFilePath))
        {
            string result = GetValueFromJSON(key, Path.GetFullPath(filePath.RelativeFilePath));
            return result;
        }

        return default;
    }

    private static FilePathInfo GetFullPath()
    {
        string relativeFilePath = $"Resources/{Thread.CurrentThread.CurrentCulture.Name}.json";
        string fullFilePath = Path.GetFullPath(relativeFilePath);

        if (!File.Exists(fullFilePath))
        {
            relativeFilePath = $"Resources/en.json";
            fullFilePath = Path.GetFullPath(relativeFilePath);
        }

        return new FilePathInfo() { 
         FullFilePath = fullFilePath, 
         RelativeFilePath= relativeFilePath
        };
    }

    private string GetValueFromJSON(string propertyName, string filePath)
    {
        if (propertyName == null || filePath == null)
        {
            return null;
        }

        using FileStream stream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using StreamReader reader = new(stream);

        JObject jsonObject = JObject.Parse(reader.ReadToEnd());
        JToken token = jsonObject.SelectToken(propertyName);

        return token?.ToString();
    }
}

public class FilePathInfo
{
    public string RelativeFilePath { get; set; }
    public string FullFilePath { get; set; }
}
 