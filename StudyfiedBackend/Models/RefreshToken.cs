using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDbGenericRepository.Attributes;

namespace StudyfiedBackend.Models
{
    [CollectionName("RefreshTokens")]
    public class RefreshToken
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // SHA-256 of the token: a leaked database cannot be replayed.
        public string TokenHash { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        // A BSON date, not the app-wide string format, so the expiry query and TTL index work.
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime ExpiresAt { get; set; }

        // Set once the token is used or logged out.
        public bool Revoked { get; set; }
    }
}
