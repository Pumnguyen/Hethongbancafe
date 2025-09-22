using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Hethongbancafe.CafeManagement.Models
{
    public class MenuItems
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;
        // Không được rỗng

        [BsonElement("category")]
        public string Category { get; set; } = string.Empty;
        // Nhóm món (cafe, trà, bánh…), có thể tạo index trong DB

        [BsonElement("price")]
        public decimal Price { get; set; }
        // > 0

        [BsonElement("description")]
        public string Description { get; set; }
        // Tùy chọn

        [BsonElement("is_available")]
        public bool IsAvailable { get; set; } = true;
        // Mặc định = true
    }
}
