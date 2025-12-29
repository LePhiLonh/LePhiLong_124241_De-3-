using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace Bài_Kiểm_Tra_Thực_Hành
{
    public partial class Form1 : Form
    {
        string connStr =
            @"Data Source=DESKTOP-SFO21VH;
              Initial Catalog=QL_NhanVien;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
            LoadPhongBan();
        }

        public void LoadPhongBan()
        {
            SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da =
                new SqlDataAdapter("SELECT DeptId, DeptName FROM Department", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cboPhongban.DataSource = dt;
            cboPhongban.DisplayMember = "DeptName";
            cboPhongban.ValueMember = "DeptId";
        }

        public void LoadNhanVien()
        {
            if (!(cboPhongban.SelectedValue is int)) return;

            SqlConnection conn = new SqlConnection(connStr);

            string sql =
                "SELECT EmpId, FullName, Salary FROM Employee WHERE DeptId = "
                + cboPhongban.SelectedValue;

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvNhanVien.DataSource = dt;
        }

        public void ThemNhanVien()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string sql = "INSERT INTO Employee (FullName, Salary, DeptId) VALUES (N'"
                + txtNhanvien.Text + "', "
                + txtLuong.Text + ", "
                + cboPhongban.SelectedValue + ")";


            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            LoadNhanVien();
        }

        public void SuaNhanVien()
        {
            if (dgvNhanVien.CurrentRow == null) return;

            SqlConnection conn = new SqlConnection(connStr);

            string sql =
                "UPDATE Employee SET FullName = N'" +
                txtNhanvien.Text + "', Salary = " +
                txtLuong.Text +
                " WHERE EmpId = " +
                dgvNhanVien.CurrentRow.Cells[0].Value;

            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            LoadNhanVien();
        }


        public void XoaNhanVien()
        {
            if (dgvNhanVien.CurrentRow == null) return;

            SqlConnection conn = new SqlConnection(connStr);

            string sql =
                "DELETE FROM Employee WHERE EmpId = " +
                dgvNhanVien.CurrentRow.Cells[0].Value;

            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            LoadNhanVien();
        }

        private void cboPhongban_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            LoadNhanVien();
        }

        private void btnThem_Click(object sender, System.EventArgs e)
        {
            ThemNhanVien();
        }

        private void btnSua_Click(object sender, System.EventArgs e)
        {
            SuaNhanVien();
        }

        private void btnXoa_Click(object sender, System.EventArgs e)
        {
            XoaNhanVien();
        }
        public decimal LayLuongTrungBinhPhong()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string sql = "SELECT AVG(Salary) FROM Employee WHERE DeptId = "
                         + cboPhongban.SelectedValue;

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            decimal luongTB = Convert.ToDecimal(cmd.ExecuteScalar());
            conn.Close();

            return luongTB;
        }
        public void SoSanhLuongVoiTrungBinhPhong()
        {
            if (dgvNhanVien.CurrentRow == null) return;

            decimal luongNV = Convert.ToDecimal(
                dgvNhanVien.CurrentRow.Cells["Salary"].Value
            );

            decimal luongTB = LayLuongTrungBinhPhong();

            if (luongNV > luongTB)
                lblSoSanh.Text = "Lương nhân viên cao hơn lương trung bình phòng";
            else if (luongNV < luongTB)
                lblSoSanh.Text = "Lương nhân viên thấp hơn lương trung bình phòng";
            else
                lblSoSanh.Text = "Lương nhân viên bằng lương trung bình phòng";
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SoSanhLuongVoiTrungBinhPhong();
        }
    }
}
