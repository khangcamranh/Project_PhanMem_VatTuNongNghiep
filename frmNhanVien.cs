using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PhanMem_CuaHangVatTuNongNghiep
{
    public partial class frmNhanVien : Form
    {
        SqlConnection conn;
        public frmNhanVien()
        {
            conn = new SqlConnection(@"Data Source=DESKTOP-RRNPJ89;Initial Catalog=QL_CuaHangQuanLyVatTuNongNghiep;Integrated Security=True");
            InitializeComponent();
        }

        private void LoadData()
        {
            conn.Open();
            string sql = "select * from NhanVien";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds, "NhanVien");
            dataGridView1.DataSource = ds.Tables["NhanVien"];
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            conn.Close();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
