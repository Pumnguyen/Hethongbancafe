using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Hethongbancafe
{
    public class Batches
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("productId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;
        // FK → Products._id, bắt buộc

        [BsonElement("lotCode")]
        public string LotCode { get; set; } = string.Empty;
        // Unique trong phạm vi sản phẩm

        [BsonElement("expiryDate")]
        public DateTime ExpiryDate { get; set; }
        // Bắt buộc nếu hasExpiry = true

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Tự sinh khi tạo
    }
}
