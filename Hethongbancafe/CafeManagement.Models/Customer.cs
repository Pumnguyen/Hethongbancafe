using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Customer
    {
        [BsonId] // Đánh dấu là khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty; // Không được rỗng

        [BsonElement("phone")]
        public string Phone { get; set; } = string.Empty; // Unique (xử lý ở tầng DB)

        [BsonElement("loyalty_points")]
        public int LoyaltyPoints { get; set; } = 0; // Mặc định = 0, ≥ 0

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Tự động sinh khi tạo mới
    }
}
