using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Tables
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("table_number")]
        public int TableNumber { get; set; } // Unique

        [BsonElement("status")]
        public string Status { get; set; } = "free";
        // free, occupied, reserved

        [BsonElement("current_order_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string CurrentOrderId { get; set; }
        // Tham chiếu đến orders, null nếu bàn trống
    }
}
