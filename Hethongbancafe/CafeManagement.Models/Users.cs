using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Hethongbancafe.CafeManagement.Models
{
    public class Users
    {
        [BsonId] // Khóa chính
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;
        // Tên đăng nhập (Unique, không rỗng)

        [BsonElement("passwordhash")]
        public string PasswordHash { get; set; } = string.Empty;
        // Mật khẩu đã mã hóa, không lưu plaintext

        [BsonElement("role")]
        public string Role { get; set; } = UserRole.Staff;
        // Vai trò người dùng: manager, staff

        [BsonElement("phone")]
        public string Phone { get; set; }
        // Số điện thoại (Unique, có thể null)

        [BsonElement("email")]
        public string Email { get; set; }
        // Địa chỉ email (Unique, có thể null)
    }

    internal static class UserRole
    {
        public const string Manager = "manager";
        public const string Staff = "staff";
    }
}
