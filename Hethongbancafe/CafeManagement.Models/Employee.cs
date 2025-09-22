using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Employee
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;
        // Tên nhân viên (không được rỗng)

        [BsonElement("role")]
        public string Role { get; set; } = EmployeeRole.Waiter;
        // Vai trò: cashier, waiter, barista (chỉ chấp nhận trong danh sách quy định)

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;
        // Trạng thái hoạt động (mặc định = true)

        [BsonElement("phone")]
        public string Phone { get; set; }
        // Số điện thoại (unique, có thể null)

        [BsonElement("email")]
        public string Email { get; set; }
        // Địa chỉ email (unique, có thể null)

        [BsonElement("address")]
        public string Address { get; set; } = string.Empty;
        // Địa chỉ cư trú (không null)

        [BsonElement("id_number")]
        public string IdNumber { get; set; } = string.Empty;
        // Số CCCD (không null, chỉ số)

        [BsonElement("date_of_birth")]
        public DateTime DateOfBirth { get; set; }
        // Ngày sinh (không null, đúng định dạng Date)
    }

    internal static class EmployeeRole
    {
        public const string Cashier = "cashier";
        public const string Waiter = "waiter";
        public const string Barista = "barista";
    }
}
