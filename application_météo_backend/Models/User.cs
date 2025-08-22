// Fichier: Models/User.cs

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace WeatherApp.API.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("username")]
        [JsonPropertyName("username")]
        public string Username { get; set; } = null!;

        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; } = null!;

        [BsonElement("favoriteCities")]
        [JsonPropertyName("favoriteCities")]
        public List<string> FavoriteCities { get; set; } = new List<string>();


        // *** NOUVELLE PROPRIÉTÉ ***
        [BsonElement("searchHistory")]
        [JsonPropertyName("searchHistory")]
        public List<string> SearchHistory { get; set; } = new List<string>();
    }
}