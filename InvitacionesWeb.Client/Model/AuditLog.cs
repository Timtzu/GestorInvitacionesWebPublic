using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InvitacionesWeb.Client.Model
{
    public class AuditLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("Username")]
        public string? Username { get; set; }

        [BsonElement("Action")]
        public string? Action { get; set; } // e.g., "Create", "Update", "Delete"

        [BsonElement("CollectionName")]
        public string? CollectionName { get; set; } // e.g., "Users", "Orders"

        [BsonElement("ChangeDocument")]
        public BsonDocument ChangeDocument { get; set; } // Flexible field for change data

        [BsonElement("Timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
