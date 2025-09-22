using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Hethongbancafe.CafeManagement.Models
{
    internal class StockOut
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("refno")]
        public string RefNo { get; set; } = string.Empty;
        // Số phiếu xuất (Unique, khuyến nghị)

        [BsonElement("exportedat")]
        public DateTime ExportedAt { get; set; }
        // Ngày/giờ xuất (bắt buộc)

        [BsonElement("warehouseId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string WarehouseId { get; set; }
        // FK → Warehouses._id (nếu dùng)

        [BsonElement("issuedby")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string IssuedBy { get; set; } = string.Empty;
        // FK → Users._id (người xuất)

        [BsonElement("reason")]
        public string Reason { get; set; } = StockOutReason.Sale;
        // SALE, INTERNAL, DAMAGE, EXPIRED

        [BsonElement("status")]
        public string Status { get; set; } = StockOutStatus.Draft;
        // DRAFT, CONFIRMED

        [BsonElement("items")]
        public List<StockOutItem> Items { get; set; } = new List<StockOutItem>();
        // Ít nhất 1 dòng hàng xuất

        [BsonElement("notes")]
        public string Notes { get; set; }
        // Ghi chú chung (tùy chọn)

        [BsonElement("createdat")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Tự sinh khi tạo mới
    }

    internal class StockOutItem
    {
        [BsonElement("productId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;
        // FK → Products._id, bắt buộc

        [BsonElement("batchId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BatchId { get; set; }
        // FK → Batches._id (nếu có)

        [BsonElement("qty")]
        public int Qty { get; set; }
        // Số lượng xuất, > 0 và ≤ tồn kho (validate ở service)

        [BsonElement("remark")]
        public string Remark { get; set; }
        // Ghi chú dòng (tùy chọn)
    }

    internal static class StockOutReason
    {
        public const string Sale = "SALE";
        public const string Internal = "INTERNAL";
        public const string Damage = "DAMAGE";
        public const string Expired = "EXPIRED";
    }

    internal static class StockOutStatus
    {
        public const string Draft = "DRAFT";
        public const string Confirmed = "CONFIRMED";
    }
}
