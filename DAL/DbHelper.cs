using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace DAL
{
    /// <summary>Các hàm dùng chung để truy cập SQL Server.</summary>
    public static class DbHelper
    {
        private static string _connectionString;

        /// <summary>Đọc từ appsettings.json (cạnh file .exe). Nếu không có thì dùng giá trị mặc định.</summary>
        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null) _connectionString = LoadConnectionString();
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        private static string LoadConnectionString()
        {
            const string macDinh = "Server=.;Database=QuanLyCuaHangTra;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(path))
                {
                    using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
                    if (doc.RootElement.TryGetProperty("ConnectionString", out JsonElement el))
                    {
                        string s = el.GetString();
                        if (!string.IsNullOrWhiteSpace(s)) return s;
                    }
                }
            }
            catch
            {
                // bỏ qua, dùng mặc định
            }
            return macDinh;
        }

        public static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        public static SqlParameter P(string name, object value) => new SqlParameter(name, value ?? DBNull.Value);

        public static SqlCommand Cmd(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] ps)
        {
            SqlCommand cmd = new SqlCommand(sql, conn, tx);
            if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
            return cmd;
        }

        public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps)
        {
            List<T> list = new List<T>();
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = Cmd(conn, null, sql, ps);
            conn.Open();
            using SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read()) list.Add(map(rd));
            return list;
        }

        public static int Execute(string sql, params SqlParameter[] ps)
        {
            try
            {
                using SqlConnection conn = GetConnection();
                using SqlCommand cmd = Cmd(conn, null, sql, ps);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw Translate(ex);
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            try
            {
                using SqlConnection conn = GetConnection();
                using SqlCommand cmd = Cmd(conn, null, sql, ps);
                conn.Open();
                return cmd.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                throw Translate(ex);
            }
        }

        /// <summary>Đổi lỗi SQL thường gặp thành thông báo tiếng Việt dễ hiểu.</summary>
        private static Exception Translate(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
                return new InvalidOperationException("Dữ liệu bị trùng với bản ghi đã có (tên đăng nhập, số điện thoại, tên, quy cách + dạng trà...).");
            if (ex.Number == 547)
                return new InvalidOperationException("Dữ liệu đang được sử dụng ở nơi khác (hoặc không hợp lệ) nên không thể thực hiện thao tác này.");
            return ex;
        }
    }

    internal static class ReaderExt
    {
        public static string Str(this SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : Convert.ToString(r.GetValue(i));
        }

        public static int Int(this SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
        }

        public static int? IntN(this SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (int?)null : Convert.ToInt32(r.GetValue(i));
        }

        public static decimal Dec(this SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0m : Convert.ToDecimal(r.GetValue(i));
        }

        public static bool Bool(this SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return !r.IsDBNull(i) && Convert.ToBoolean(r.GetValue(i));
        }

        public static DateTime Date(this SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? DateTime.MinValue : Convert.ToDateTime(r.GetValue(i));
        }
    }
}
