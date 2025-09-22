using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Hethongbancafe.CafeManagement.Models
{
    public class StockOutItems
    {
        [BsonElement("productid")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;
        // FK → Products._id, bắt buộc

        [BsonElement("batchid")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BatchId { get; set; }
        // FK → Batches._id (nếu theo lô)

        [BsonElement("qty")]
        public int Qty { get; set; }
        // Số lượng xuất, > 0 và ≤ tồn hiện tại (validate ở service)

        [BsonElement("unitprice")]
        public decimal UnitPrice { get; set; }
        // Giá trị đơn vị (tùy chọn, khi tính trị giá xuất kho)

        [BsonElement("remark")]
        public string Remark { get; set; }
        // Ghi chú dòng (tùy chọn)
    }
}
