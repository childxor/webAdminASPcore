using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace lottoly_pound.Services
{
    // บริการสำหรับการเชื่อมต่อฐานข้อมูล / 数据库连接服务
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // สร้างการเชื่อมต่อฐานข้อมูล / 创建数据库连接
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // ทดสอบการเชื่อมต่อฐานข้อมูล / 测试数据库连接
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

