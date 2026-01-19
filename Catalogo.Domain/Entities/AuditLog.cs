

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Catalogo.Domain.Entities
{
    public class AuditLog
    {
        [BsonId] 
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Action { get; set; }
        public string UserId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Payload { get; set; }
    }
}
