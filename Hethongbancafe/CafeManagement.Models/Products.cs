using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Products
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("code")]
        public string Code { get; set; } = string.Empty;
        // Mã sản phẩm (Unique, không rỗng)

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;
        // Tên sản phẩm (không rỗng)

        [BsonElement("unit")]
        public string Unit { get; set; } = string.Empty;
        // Đơn vị tính (vd: kg, gói, chai)

        [BsonElement("category")]
        public string Category { get; set; }
        // Nhóm sản phẩm (tùy chọn)

        [BsonElement("imageurl")]
        public string ImageUrl { get; set; }
        // Hình ảnh sản phẩm (tùy chọn)

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;
        // Trạng thái hoạt động (mặc định = true)

        [BsonElement("price")]
        public decimal Price { get; set; }
        // Giá sản phẩm (không rỗng, nên dùng decimal để tránh lỗi số thực)
    }
}
