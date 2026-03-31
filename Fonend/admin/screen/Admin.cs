using Fonend.admin.api.user;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fonend.admin.screen
{
    public partial class Admin : Form
    {
        // 1. Khai báo biến lưu trạng thái
        private bool isDragging = false;
        private Point lastCursorPos;
        private Point lastFormPos;
        private readonly AdminUserApi _userApi = new AdminUserApi();
        public Admin()
        {
            InitializeComponent();
            // Thiết lập Grid để chọn nguyên dòng cho dễ click
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private async void Admin_Load(object sender, EventArgs e)
        {
            await LoadUserData();
        }
        // --- HÀM LOAD DỮ LIỆU LÊN GRID ---
        private async Task LoadUserData()
        {
            try
            {
                var users = await _userApi.GetAllUsersAsync();
                if (users != null)
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = users;

                    // Việt hóa tiêu đề
                    dataGridView1.Columns["FullName"].HeaderText = "Họ Tên";
                    dataGridView1.Columns["Email"].HeaderText = "Email";
                    dataGridView1.Columns["DepartmentName"].HeaderText = "Phòng Ban";
                    dataGridView1.Columns["Position"].HeaderText = "Chức Vụ";
                    dataGridView1.Columns["Status"].HeaderText = "Trạng Thái";

                    // MẸO: Ẩn cột ID thật và FakeId đi cho đỡ rối mắt Admin
                    if (dataGridView1.Columns.Contains("Id")) dataGridView1.Columns["Id"].Visible = false;
                    if (dataGridView1.Columns.Contains("FakeId")) dataGridView1.Columns["FakeId"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load danh sách: " + ex.Message); }
        }
        // --- HÀM LOAD DỮ LIỆU MỀM ---

        private void iconButton4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Admin_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursorPos = Cursor.Position; // Vị trí chuột thực tế trên màn hình
                lastFormPos = this.Location;     // Vị trí của Form hiện tại
            }
        }

        private void Admin_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // Tính độ chênh lệch di chuyển (Delta)
                int diffX = Cursor.Position.X - lastCursorPos.X;
                int diffY = Cursor.Position.Y - lastCursorPos.Y;

                // Cập nhật vị trí mới = Vị trí cũ + Độ lệch
                this.Location = new Point(lastFormPos.X + diffX, lastFormPos.Y + diffY);
            }
        }

        private void Admin_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // 1. LẤY FAKE ID (STRING) thay vì ID thật
                    string fakeId = dataGridView1.Rows[e.RowIndex].Cells["FakeId"].Value.ToString();

                    // 2. Gọi API chi tiết bằng FakeId
                    var detail = await _userApi.GetUserByIdAsync(fakeId);

                    if (detail != null)
                    {
                        string info = $"--- CHI TIẾT NHÂN VIÊN ---\n" +
                                      $"Họ tên: {detail.FullName}\n" +
                                      $"Phòng ban: {detail.DepartmentName}\n" +
                                      $"Số ĐT: {detail.Phone}\n" +
                                      $"Địa chỉ: {detail.Address}\n" +
                                      $"Số tài khoản: {detail.BankAccount} ({detail.BankName})";
                        MessageBox.Show(info, "Thông tin nhân viên");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }

        }

        private async void button1_loadlaiuser_Click(object sender, EventArgs e)
        {
            // Lưu lại vị trí hàng đang chọn hiện tại
            int currentRowIndex = dataGridView1.CurrentRow?.Index ?? 0;

            await LoadUserData(); // Hàm load list ông đã viết ở trên

            // Trỏ lại đúng hàng cũ nếu danh sách vẫn còn đủ hàng
            if (dataGridView1.Rows.Count > currentRowIndex)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[currentRowIndex].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[currentRowIndex].Cells[0];
            }
        }

        private async void button2_khoa_Click(object sender, EventArgs e)
        {
            string fakeId = GetSelectedUserFakeId();
            if (fakeId == null) return;

            if (MessageBox.Show("Khóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool success = await _userApi.ToggleUserStatusAsync(fakeId, true);
                if (success)
                {
                    MessageBox.Show("Đã khóa!");
                    await LoadUserData();
                }
            }
        }

        private async void button3_mokhoa_Click(object sender, EventArgs e)
        {
            string fakeId = GetSelectedUserFakeId();
            if (fakeId == null) return;

            if (await _userApi.ToggleUserStatusAsync(fakeId, false))
            {
                MessageBox.Show("Đã mở khóa!");
                await LoadUserData();
            }
        }

        private async void button4_chamconghomnay_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await _userApi.GetDailyDashboardAsync(DateTime.Now);
                if (data != null)
                {
                    // Lấy danh sách tên những người đi làm để hiện cho Admin xem
                    string namesPresent = string.Join(", ", data.Details.PresentDetails.Select(p => p.FullName));

                    string info = $"--- THỐNG KÊ NGÀY {data.Date} ---\n" +
                                  $"1. Tổng nhân sự: {data.Summary.TotalStaff}\n" +
                                  $"2. Đi làm: {data.Summary.Present} người\n" +
                                  $"   Danh sách: {(string.IsNullOrEmpty(namesPresent) ? "Trống" : namesPresent)}\n" +
                                  $"3. Đúng giờ: {data.Summary.OnTime}\n" +
                                  $"4. Đi muộn: {data.Summary.Late}\n" +
                                  $"5. Nghỉ phép: {data.Summary.OnLeave}\n" +
                                  $"6. Vắng không phép: {data.Summary.Absent}";

                    MessageBox.Show(info, "Báo Cáo Dashboard");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load Dashboard: " + ex.Message); }
        }

        private async void button5_chamcongtheothang_Click(object sender, EventArgs e)
        {
            string fakeId = GetSelectedUserFakeId();
            if (fakeId == null) return;

            int m = DateTime.Now.Month;
            int y = DateTime.Now.Year;

            try
            {
                var summary = await _userApi.GetMonthlySummaryAsync(fakeId, m, y);
                if (summary != null)
                {
                    string msg = $"Nhân viên: {dataGridView1.CurrentRow.Cells["FullName"].Value}\n" +
                                 $"Công thực tế: {summary.Stats.TotalWorkingDays} ngày\n" +
                                 $"Nghỉ phép: {summary.Stats.LeaveDays} ngày";
                    MessageBox.Show(msg, $"Thống kê {m}/{y}");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
        private int GetSelectedUserId()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                return Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            }
            MessageBox.Show("Vui lòng chọn một nhân viên trong danh sách!");
            return -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Khởi tạo instance của form DonXinNghi
            DonXinNghi frmDonNghi = new DonXinNghi();

            // Hiển thị form lên
            // Dùng Show() để form cũ vẫn hoạt động song song được
            frmDonNghi.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Xác nhận đăng xuất
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 2. Xóa Token để bảo mật (Dùng class TokenStorage ông đã viết)
                Fonend.api.jwt.TokenStorage.Clear();

                // 3. Khởi tạo lại Form đăng nhập (Form1)
                Form1 loginForm = new Form1();

                // 4. Thiết lập vị trí để hiệu ứng chuyển trang mượt mà (giống cách ông làm ở Form1)
                loginForm.StartPosition = FormStartPosition.Manual;
                loginForm.Location = this.Location;

                // 5. Hiện Form đăng nhập và ĐÓNG hoàn toàn Form hiện tại
                loginForm.Show();
                this.Dispose(); // Giải phóng bộ nhớ của Form hiện tại
                this.Close();
            }
        }
        // --- HÀM HELPER LẤY ID ĐANG CHỌN (Đã sửa thành string) ---
        private string GetSelectedUserFakeId()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                return dataGridView1.CurrentRow.Cells["FakeId"].Value.ToString();
            }
            MessageBox.Show("Vui lòng chọn một nhân viên!");
            return null;
        }
    }
}
