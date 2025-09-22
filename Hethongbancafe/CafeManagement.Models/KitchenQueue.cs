using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Hethongbancafe.CafeManagement.Models
{
    internal class KitchenQueue
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("order_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string OrderId { get; set; } = string.Empty;
        // Bắt buộc, tham chiếu Orders

        [BsonElement("items")]
        public List<KitchenItem> Items { get; set; } = new List<KitchenItem>();
        // Danh sách món cần pha chế

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Tự sinh khi đưa vào hàng đợi
    }

    public class KitchenItem
    {
        [BsonElement("menu_item_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string MenuItemId { get; set; } = string.Empty;
        // Tham chiếu MenuItems

        [BsonElement("quantity")]
        public int Quantity { get; set; } = 1;
        // Số lượng cần pha chế

        [BsonElement("status")]
        public string Status { get; set; } = KitchenItemStatus.Pending;
        // pending, in_progress, done
    }

    internal static class KitchenItemStatus
    {
        public const string Pending = "pending";
        public const string InProgress = "in_progress";
        public const string Done = "done";
    }
}
