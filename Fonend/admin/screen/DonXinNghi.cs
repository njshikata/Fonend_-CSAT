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

    public partial class DonXinNghi : Form
    {
        private readonly AdminUserApi _userApi = new AdminUserApi();
        private bool isDragging = false;
        private Point lastCursorPos;
        private Point lastFormPos;
        public DonXinNghi()
        {
            InitializeComponent();
            // Thiết lập Grid
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Đăng ký sự kiện chọn hàng để hiện chi tiết
        }

        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            await LoadLeavesData();
        }
        // --- 1. HÀM LOAD DỮ LIỆU & TÔ MÀU ---
        // --- 1. HÀM LOAD TOÀN BỘ ĐƠN ---
        private async Task LoadLeavesData()
        {
            try
            {
                var list = await _userApi.GetAllLeavesAsync();
                if (list != null)
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = list;

                    // Việt hóa tiêu đề
                    dataGridView1.Columns["Id"].HeaderText = "Mã Đơn";
                    dataGridView1.Columns["FullName"].HeaderText = "Nhân Viên";
                    dataGridView1.Columns["LeaveType"].HeaderText = "Loại Nghỉ";
                    dataGridView1.Columns["StartDate"].HeaderText = "Từ Ngày";
                    dataGridView1.Columns["EndDate"].HeaderText = "Đến Ngày";
                    dataGridView1.Columns["Status"].HeaderText = "Trạng Thái";

                    // Ẩn cột Lý do trên Grid cho gọn, vì mình sẽ hiện ở phần Chi tiết riêng
                    if (dataGridView1.Columns.Contains("Reason"))
                        dataGridView1.Columns["Reason"].Visible = false;

                    ApplyRowColors();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải đơn: " + ex.Message); }
        }

        // --- 2. LOGIC TÔ MÀU: XANH (Approved) - ĐỎ (Rejected) ---
        // --- 3. TÔ MÀU TRẠNG THÁI ---
        private void ApplyRowColors()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Status"].Value == null) continue;
                string status = row.Cells["Status"].Value.ToString();

                if (status == "Approved")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (status == "Rejected")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 120, 120); // Đỏ nhạt
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
        private async void iconButton4_loadlaidon_Click(object sender, EventArgs e)
        {
            await LoadLeavesData();
        }

        private async void iconButton1__duyetdon_Click(object sender, EventArgs e)
        {
            await ReviewAction("Approved");
        }

        private async void iconButton2_tuchoi_Click(object sender, EventArgs e)
        {
            await ReviewAction("Rejected");
        }

        private void iconButton3_thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplyRowColors();
        }

        private async void DonXinNghi_Load(object sender, EventArgs e)
        {
            await LoadLeavesData();
        }

        private void DonXinNghi_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                // Lưu vị trí chuột hiện tại trên màn hình
                lastCursorPos = Cursor.Position;
                // Lưu vị trí hiện tại của Form
                lastFormPos = this.Location;
            }
        }

        private void DonXinNghi_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // Tính toán độ chênh lệch (Delta) di chuyển của chuột
                int diffX = Cursor.Position.X - lastCursorPos.X;
                int diffY = Cursor.Position.Y - lastCursorPos.Y;

                // Cập nhật vị trí mới cho Form = Vị trí cũ + Độ chênh lệch
                this.Location = new Point(lastFormPos.X + diffX, lastFormPos.Y + diffY);
            }
        }

        private void DonXinNghi_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Ngừng kéo khi buông chuột
                isDragging = false;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra để tránh lỗi khi bấm vào tiêu đề cột (RowIndex = -1)
            if (e.RowIndex >= 0)
            {
                // 1. Lấy dòng hiện tại
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // 2. Trích xuất đầy đủ các trường dữ liệu
                string id = row.Cells["Id"].Value?.ToString();
                string name = row.Cells["FullName"].Value?.ToString();
                string type = row.Cells["LeaveType"].Value?.ToString();
                string reason = row.Cells["Reason"].Value?.ToString();
                string status = row.Cells["Status"].Value?.ToString();

                // Ép kiểu ngày tháng để hiển thị cho đẹp (dd/MM/yyyy)
                DateTime startDate = Convert.ToDateTime(row.Cells["StartDate"].Value);
                DateTime endDate = Convert.ToDateTime(row.Cells["EndDate"].Value);

                // --- CÁCH A: Đổ vào các Control trên giao diện (Khuyên dùng) ---
                // Ông hãy tạo các Label/TextBox tương ứng rồi bỏ comment các dòng dưới nhé:

                /*
                lblDetailID.Text = "Mã đơn: " + id;
                lblDetailName.Text = "Nhân viên: " + name;
                lblDetailType.Text = "Loại nghỉ: " + type;
                lblDetailTime.Text = $"Thời gian: {startDate:dd/MM/yyyy} -> {endDate:dd/MM/yyyy}";
                txtDetailReason.Text = reason; // Dùng TextBox Multiline hoặc RichTextBox cho lý do dài
                lblDetailStatus.Text = "Trạng thái: " + status;
                */

                // --- CÁCH B: Hiện một thông báo tổng hợp (Nếu chưa làm kịp UI) ---
                string fullDetail = $@"--- CHI TIẾT ĐƠN XIN NGHỈ ---
                                            Mã đơn: {id}
                                            Nhân viên: {name}
                                            Loại nghỉ: {type}
                                            Từ ngày: {startDate:dd/MM/yyyy}
                                            Đến ngày: {endDate:dd/MM/yyyy}
                                            ------------------------------
                                            Lý do: 
                                            {reason}
                                            ------------------------------
                                            Trạng thái hiện tại: {status}";

                // Tạm thời hiện lên để check dữ liệu
                // MessageBox.Show(fullDetail, "Thông tin chi tiết đơn hàng");
            }

        }
        private async Task ReviewAction(string status)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn 1 đơn xin nghỉ trong danh sách!");
                return;
            }

            int leaveId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            string name = dataGridView1.CurrentRow.Cells["FullName"].Value.ToString();
            string msg = status == "Approved" ? "CHẤP THUẬN" : "TỪ CHỐI";

            if (MessageBox.Show($"Xác nhận {msg} đơn của {name}?", "Xác nhận Admin", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool success = await _userApi.ReviewLeaveAsync(leaveId, status);
                if (success)
                {
                    MessageBox.Show("Cập nhật trạng thái thành công!");
                    await LoadLeavesData(); // Load lại để đổi màu
                }
            }
        }

        private void iconButton4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
