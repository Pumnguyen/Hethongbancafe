using MongoDB.Bson;
using MongoDB.Driver;
using Hethongbancafe.CafeManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hethongbancafe.CafeManagement.DAL
{
    public class ProductDAL
    {
        private readonly IMongoCollection<Products> _products;

        public ProductDAL(MongoDbContext context)
        {
            _products = context.GetCollection<Products>("Products");
        }

        // Create
        public async Task AddProductAsync(Products product)
        {
            await _products.InsertOneAsync(product);
        }

        // Read all
        public async Task<List<Products>> GetAllProductsAsync()
        {
            return await _products.Find(new BsonDocument()).ToListAsync();
        }

        // Read by Id
        public async Task<Products> GetProductByIdAsync(string id)
        {
            return await _products.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        // Update
        public async Task UpdateProductAsync(string id, Products updatedProduct)
        {
            await _products.ReplaceOneAsync(p => p.Id == id, updatedProduct);
        }

        // Delete
        public async Task DeleteProductAsync(string id)
        {
            await _products.DeleteOneAsync(p => p.Id == id);
        }
    }
}
