using System;
using System.Text.Json;

namespace Servicenear.UtilitesApi.Utilities
{
    /// <summary>
    /// Helper methods for JSON parsing and manipulation.
    /// </summary>
    public static class JsonHelpers
    {
        public static string? ParseJsonValue(this string? json, string key)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            if (string.IsNullOrWhiteSpace(key))
                throw null;

            try
            {
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.TryGetProperty(key, out var element)
                    ? element.GetString()
                    : null;
            }
            catch (JsonException)
            {
                // Invalid JSON
                return null;
            }
        }

        public static string? GetSellerGuidFromJson(this string? json)
        {
            return ParseJsonValue(json, "SellerUnique");
        }

        

    }

}


