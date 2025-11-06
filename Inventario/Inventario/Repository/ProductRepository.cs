using Inventario.Models;
using System.Data;
using System.Data.SqlClient;
using Dapper;

namespace Inventario.Repository
{
    public class ProductRepository : IProductRepository
    {

        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);            
        }

        
        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            
            var sql = @"
                SELECT 
                    p.Id, p.SKU, p.Name, p.Description, p.CreatedAt,
                    ps.Id, ps.LotNumber, ps.EntryDate, ps.Quantity, ps.Price, ps.ProductId
                FROM Products p
                LEFT JOIN ProductStock ps ON p.Id = ps.ProductId";

            using (var connection = CreateConnection())
            {
                var productDict = new Dictionary<int, Product>();

                var products = await connection.QueryAsync<Product, ProductStock, Product>(
                    sql,
                    (product, stock) =>
                    {
                        if (!productDict.TryGetValue(product.Id, out var currentProduct))
                        {
                            currentProduct = product;
                            productDict.Add(currentProduct.Id, currentProduct);
                        }

                        if (stock != null)
                        {
                            currentProduct.StockEntries.Add(stock);
                        }
                        return currentProduct;
                    },
                    splitOn: "Id" 
                );

                return productDict.Values.ToList();
            }
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            var sql = @"
                SELECT * FROM Products p WHERE p.Id = @Id;
                SELECT * FROM ProductStock ps WHERE ps.ProductId = @Id;";

            using (var connection = CreateConnection())
            using (var multi = await connection.QueryMultipleAsync(sql, new { Id = id }))
            {
                var product = await multi.ReadSingleOrDefaultAsync<Product>();
                if (product != null)
                {
                    product.StockEntries = (await multi.ReadAsync<ProductStock>()).ToList();
                }
                return product;
            }
        }

        public async Task<int> CreateProductAsync(Product product)
        {
            var sql = @"
                INSERT INTO Products (SKU, Name, Description, CreatedAt)
                VALUES (@SKU, @Name, @Description, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() as int)"; 

            using (var connection = CreateConnection())
            {
                var newId = await connection.QuerySingleAsync<int>(sql, product);
                return newId;
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            var sql = @"
                UPDATE Products
                SET SKU = @SKU,
                    Name = @Name,
                    Description = @Description
                WHERE Id = @Id";

            using (var connection = CreateConnection())
            {
                var affectedRows = await connection.ExecuteAsync(sql, product);
                return affectedRows > 0; 
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var sql = "DELETE FROM Products WHERE Id = @Id";
            using (var connection = CreateConnection())
            {
                var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
                return affectedRows > 0;
            }
        }

        
        public async Task<int> CreateProductStockAsync(ProductStock stock)
        {
            var sql = @"
                INSERT INTO ProductStock (LotNumber, EntryDate, Quantity, Price, ProductId)
                VALUES (@LotNumber, @EntryDate, @Quantity, @Price, @ProductId);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            using (var connection = CreateConnection())
            {
                var newId = await connection.QuerySingleAsync<int>(sql, stock);
                return newId;
            }
        }

        public async Task<bool> UpdateProductStockAsync(ProductStock stock)
        {
            var sql = @"
                UPDATE ProductStock
                SET LotNumber = @LotNumber,
                    EntryDate = @EntryDate,
                    Quantity = @Quantity,
                    Price = @Price
                WHERE Id = @Id";

            using (var connection = CreateConnection())
            {
                var affectedRows = await connection.ExecuteAsync(sql, stock);
                return affectedRows > 0;
            }
        }

        public async Task<bool> DeleteProductStockAsync(int id)
        {
            var sql = "DELETE FROM ProductStock WHERE Id = @Id";
            using (var connection = CreateConnection())
            {
                var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
                return affectedRows > 0;
            }
        }


    }
}
