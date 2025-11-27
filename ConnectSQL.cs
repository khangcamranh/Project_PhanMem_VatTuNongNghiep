using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace PhanMem_CuaHangVatTuNongNghiep
{
    internal class ConnectSQL
    {

        private static SqlConnection GetConnect()
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-RRNPJ89;Initial Catalog=QL_CuaHangQuanLyVatTuNongNghiep;Integrated Security=True");
            return conn;
        }

        private static SqlConnection conn;

        public static void OpenConnect()
        {
            conn = GetConnect();
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
        }

        public static void CloseConnect()
        {
            if (conn.State == ConnectionState.Open && conn != null)
            {
                conn.Close();
            }
        }

        // Hàm chạy lệnh SQL lấy dữ liệu 
        public static DataTable Load(string sql)
        {
            OpenConnect();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Hàm chạy lệnh SQL thêm, sửa, xóa
        public static string RunQuery(string sql)
        {
            OpenConnect();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
            CloseConnect();
            return "Success";
        }

        // Hàm kiểm tra tồn tại của dữ liệu
        public static bool ExcuteReader_bool(string sql)
        {
            OpenConnect();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                reader.Close();
                return true;
            }
            else
            {
                reader.Close();
                return false;
            }
        }

        // Hàm trả về một giá trị nào đó mà ta tìm
        public static string ExcuteScalar_bool(string sql)
        {
            OpenConnect();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            return cmd.ExecuteScalar().ToString();
        }


    }
}
