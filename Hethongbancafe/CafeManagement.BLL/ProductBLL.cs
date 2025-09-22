using Hethongbancafe.CafeManagement.DAL;
using Hethongbancafe.CafeManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hethongbancafe.CafeManagement.BLL
{
    public class ProductBLL
    {
        private readonly ProductDAL _productDal;

        public ProductBLL(MongoDbContext context)
        {
            _productDal = new ProductDAL(context);
        }

        // Thêm sản phẩm mới (có kiểm tra Code, Name, Price)
        public async Task<bool> AddProductAsync(Products product)
        {
            if (string.IsNullOrWhiteSpace(product.Code))
                throw new ArgumentException("Mã sản phẩm không được để trống");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Tên sản phẩm không được để trống");

            if (product.Price <= 0)
                throw new ArgumentException("Giá sản phẩm phải lớn hơn 0");

            // TODO: Có thể thêm check Code trùng trong DB
            await _productDal.AddProductAsync(product);
            return true;
        }

        // Lấy danh sách tất cả sản phẩm
        public async Task<List<Products>> GetAllProductsAsync()
        {
            return await _productDal.GetAllProductsAsync();
        }

        // Lấy sản phẩm theo Id
        public async Task<Products> GetProductByIdAsync(string id)
        {
            return await _productDal.GetProductByIdAsync(id);
        }

        // Cập nhật sản phẩm
        public async Task<bool> UpdateProductAsync(string id, Products updatedProduct)
        {
            if (string.IsNullOrWhiteSpace(updatedProduct.Name))
                throw new ArgumentException("Tên sản phẩm không được để trống");

            if (updatedProduct.Price <= 0)
                throw new ArgumentException("Giá sản phẩm phải lớn hơn 0");

            await _productDal.UpdateProductAsync(id, updatedProduct);
            return true;
        }

        // Xóa sản phẩm
        public async Task<bool> DeleteProductAsync(string id)
        {
            await _productDal.DeleteProductAsync(id);
            return true;
        }
    }
}
