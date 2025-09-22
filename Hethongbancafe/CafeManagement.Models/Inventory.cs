using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Inventory
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("productId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;
        // FK → Products._id, bắt buộc

        [BsonElement("batchId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BatchId { get; set; }
        // FK → Batches._id, có thể null nếu không quản lý theo lô

        [BsonElement("quantity")]
        public int Quantity { get; set; } = 0;
        // Mặc định = 0, phải ≥ 0

        [BsonElement("lastUpdatedAt")]
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
        // Tự động cập nhật khi thay đổi
    }
}
