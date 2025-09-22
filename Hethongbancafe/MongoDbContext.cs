using MongoDB.Driver;

namespace Hethongbancafe
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        // Connection string & Database name đặt ở đây
        private const string ConnectionString = "mongodb://localhost:27017";
        private const string DatabaseName = "CafeManagementDB";

        private static MongoClient _client;

        public MongoDbContext()
        {
            _client = new MongoClient(ConnectionString);
            _database = _client.GetDatabase(DatabaseName);
        }

        // Hàm lấy collection generic
        public IMongoCollection<T> GetCollection<T>(string collectionName)
        {
            return _database.GetCollection<T>(collectionName);
        }
    }
}
