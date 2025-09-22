using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Orders
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("table_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TableId { get; set; }
        // Tham chiếu tables, null nếu mang đi

        [BsonElement("customer_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string CustomerId { get; set; }
        // Tùy chọn

        [BsonElement("employee_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string EmployeeId { get; set; } = string.Empty;
        // Nhân viên phục vụ (bắt buộc)

        [BsonElement("status")]
        public string Status { get; set; } = OrderStatus.InProgress;
        // Enum: in_progress, completed, cancelled

        [BsonElement("order_items")]
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        // Danh sách món (embedded documents)

        [BsonElement("total_amount")]
        public decimal TotalAmount { get; set; } = 0;
        // ≥ 0

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Thời điểm tạo
    }

    public static class OrderStatus
    {
        public const string InProgress = "in_progress";
        public const string Completed = "completed";
        public const string Cancelled = "cancelled";
    }

    public class OrderItem
    {
        [BsonElement("menu_item_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string MenuItemId { get; set; } = string.Empty;

        [BsonElement("quantity")]
        public int Quantity { get; set; } = 1;

        [BsonElement("price")]
        public decimal Price { get; set; } = 0;
        // Giá tại thời điểm order

        [BsonElement("note")]
        public string Note { get; set; }
        // Ghi chú thêm (tùy chọn, ví dụ: ít đường, không đá)
    }
}
