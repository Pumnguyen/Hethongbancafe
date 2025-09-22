using Hethongbancafe;                      // MongoDbContext
using Hethongbancafe.CafeManagement.BLL;   // ProductBLL
using Hethongbancafe.CafeManagement.Models;// Products
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace Hethongbancafe.CafeManagement.UI
{
    public partial class ProductManagementForm : Form
    {
        private readonly ProductBLL _productBll;

        public ProductManagementForm()
        {
            InitializeComponent();

            // Khởi tạo BLL dùng MongoDbContext dùng chung
            var context = new MongoDbContext();
            _productBll = new ProductBLL(context);

            // Nạp dữ liệu khi form load
            this.Load += async (_, __) => await RefreshGridAsync();
        }

        /// <summary>
        /// Lấy tất cả product và bind thẳng vào DataGridView.
        /// Không cấu hình cột thủ công, để grid tự generate.
        /// </summary>
        private async Task RefreshGridAsync()
        {
            try
            {
                var items = await _productBll.GetAllProductsAsync();

                // Đặt DataSource = null trước khi gán list mới để force refresh
                dgvProducts1.AutoGenerateColumns = true;
                dgvProducts1.DataSource = null;
                dgvProducts1.DataSource = items;

                // Tuỳ chọn: ẩn các field không muốn xem (nếu cần)
                // dgvProducts.Columns["ImageUrl"].Visible = false;
                // dgvProducts.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải sản phẩm: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

           // (Tuỳ chọn) nút Refresh gọi lại nạp lưới
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshGridAsync();
        }
        private void dgvProducts1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
