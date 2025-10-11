using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;

namespace Common.Models
{
    public abstract class MongoDocument
    {
        [BsonId]
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime LastChangeAt { get; set; } = DateTime.UtcNow;
    }
}
