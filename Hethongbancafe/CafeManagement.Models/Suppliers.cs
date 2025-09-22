using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Suppliers
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;
        // Tên nhà cung cấp (không rỗng)

        [BsonElement("phone")]
        public string Phone { get; set; }
        // Số điện thoại (unique - khuyến nghị)

        [BsonElement("email")]
        public string Email { get; set; }
        // Email (unique - khuyến nghị)

        [BsonElement("address")]
        public string Address { get; set; }
        // Địa chỉ (tùy chọn)

        [BsonElement("contactperson")]
        public string ContactPerson { get; set; }
        // Người liên hệ (tùy chọn)

        [BsonElement("isactive")]
        public bool IsActive { get; set; } = true;
        // Trạng thái, mặc định = true

        [BsonElement("supply_product")]
        public string SupplyProduct { get; set; } = string.Empty;
        // Sản phẩm cung cấp (không rỗng)
    }
}
