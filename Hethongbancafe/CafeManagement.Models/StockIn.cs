using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Hethongbancafe.CafeManagement.Models
{
    public class StockIn
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("refNo")]
        public string RefNo { get; set; } = string.Empty;
        // Số phiếu nhập (Unique, khuyến nghị)

        [BsonElement("importedAt")]
        public DateTime ImportedAt { get; set; }
        // Ngày/giờ nhập (bắt buộc)

        [BsonElement("supplierId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SupplierId { get; set; }
        // FK → Suppliers._id

        [BsonElement("receivedBy")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReceivedBy { get; set; } = string.Empty;
        // FK → Users._id (người nhận)

        [BsonElement("status")]
        public string Status { get; set; } = StockInStatus.Draft;
        // DRAFT, CONFIRMED

        [BsonElement("items")]
        public List<StockInItem> Items { get; set; } = new List<StockInItem>();
        // Ít nhất 1 dòng

        [BsonElement("notes")]
        public string Notes { get; set; }
        // Ghi chú chung (tùy chọn)

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Tự sinh khi tạo mới
    }

    public class StockInItem
    {
        [BsonElement("productId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;
        // FK → Products._id

        [BsonElement("batchId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BatchId { get; set; }
        // FK → Batches._id (nếu có)

        [BsonElement("quantity")]
        public int Quantity { get; set; }
        // Số lượng nhập

        [BsonElement("unitPrice")]
        public decimal UnitPrice { get; set; }
        // Giá nhập đơn vị
    }

    internal static class StockInStatus
    {
        public const string Draft = "DRAFT";
        public const string Confirmed = "CONFIRMED";
    }
}
