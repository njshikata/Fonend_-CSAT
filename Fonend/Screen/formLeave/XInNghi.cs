using Fonend.api.Leave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fonend.Screen.formLeave
{
    public partial class XInNghi : Form
    {
        private readonly LeaveApi _leaveApi = new LeaveApi();
        // Khai báo biến để lưu trạng thái và tọa độ
        private bool isDragging = false;
        private Point lastCursorPos;
        private Point lastFormPos;
        public XInNghi()
        {
            InitializeComponent();
        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            GroupBox gb = (GroupBox)sender;
            Graphics g = e.Graphics;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // A. VẼ LỚP NỀN KÍNH MỜ
            using (SolidBrush glassBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(glassBrush, 0, 0, gb.Width, gb.Height);
            }

            // B. VẼ VIỀN NEON
            // 1. Viền ngoài phát sáng Tím mờ
            Color glowColor = Color.FromArgb(100, 191, 0, 255);
            using (Pen pGlow = new Pen(glowColor, 4))
            {
                g.DrawRectangle(pGlow, 2, 2, gb.Width - 4, gb.Height - 4);
            }

            // 2. Viền trong sắc nét Trắng pha Tím
            Color borderColor = Color.FromArgb(200, 255, 255, 255);
            using (Pen pBorder = new Pen(borderColor, 1))
            {
                g.DrawRectangle(pBorder, 0, 0, gb.Width - 1, gb.Height - 1);
            }
        }

        private void groupBox2_Paint(object sender, PaintEventArgs e)
        {
            GroupBox gb = (GroupBox)sender;
            Graphics g = e.Graphics;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // A. VẼ LỚP NỀN KÍNH MỜ
            using (SolidBrush glassBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(glassBrush, 0, 0, gb.Width, gb.Height);
            }

            // B. VẼ VIỀN NEON
            // 1. Viền ngoài phát sáng Tím mờ
            Color glowColor = Color.FromArgb(100, 191, 0, 255);
            using (Pen pGlow = new Pen(glowColor, 4))
            {
                g.DrawRectangle(pGlow, 2, 2, gb.Width - 4, gb.Height - 4);
            }

            // 2. Viền trong sắc nét Trắng pha Tím
            Color borderColor = Color.FromArgb(200, 255, 255, 255);
            using (Pen pBorder = new Pen(borderColor, 1))
            {
                g.DrawRectangle(pBorder, 0, 0, gb.Width - 1, gb.Height - 1);
            }
        }

        private void textBox1_lyDO_TextChanged(object sender, EventArgs e)
        {
            KiemTraNgayHopLe();
        }

        private void dateTimePicker2_ngaybatdaunghi_ValueChanged(object sender, EventArgs e)
        {
            KiemTraNgayHopLe();
        }

        private void dateTimePicker1_ngaydilamlai_ValueChanged(object sender, EventArgs e)
        {

        }
        private void KiemTraNgayHopLe()
        {
            if (dateTimePicker1_ngaydilamlai.Value.Date < dateTimePicker2_ngaybatdaunghi.Value.Date)
            {
                // Nếu chọn ngày kết thúc trước ngày bắt đầu thì báo đỏ hoặc chỉnh lại
                dateTimePicker1_ngaydilamlai.CalendarTitleBackColor = Color.Red;
            }
        }
        private void textBox2_lydochitiet_TextChanged(object sender, EventArgs e)
        {

        }

        private void iconButton2_thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void iconButton1_gui_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra sơ bộ (Validate)
                if (string.IsNullOrWhiteSpace(textBox1_lyDO.Text) || string.IsNullOrWhiteSpace(textBox2_lydochitiet.Text))
                {
                    MessageBox.Show("Ông giáo đừng để trống lý do, sếp không duyệt đâu!", "Thông báo");
                    return;
                }

                if (dateTimePicker1_ngaydilamlai.Value.Date < dateTimePicker2_ngaybatdaunghi.Value.Date)
                {
                    MessageBox.Show("Ngày quay lại làm việc phải sau ngày bắt đầu nghỉ chứ!", "Lỗi logic");
                    return;
                }

                // Chặn bấm nút liên tục
                iconButton1_gui.Enabled = false;
                iconButton1_gui.Text = "Đang gửi...";

                // Đóng gói Request
                var req = new LeaveSubmitRequest
                {
                    LeaveType = textBox1_lyDO.Text, // Ví dụ: Nghỉ ốm
                    StartDate = dateTimePicker2_ngaybatdaunghi.Value.Date,
                    EndDate = dateTimePicker1_ngaydilamlai.Value.Date,
                    Reason = textBox2_lydochitiet.Text // Nội dung chi tiết
                };

                // Bắn API lên Backend
                var result = await _leaveApi.SubmitLeaveAsync(req);

                if (result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Thành công");
                    this.DialogResult = DialogResult.OK; // Trả kết quả về để Form chính load lại lịch
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result.Message, "Lỗi");
                    iconButton1_gui.Enabled = true;
                    iconButton1_gui.Text = "Gửi đơn";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sập hệ thống rồi: " + ex.Message);
                iconButton1_gui.Enabled = true;
            }
        }

        private void XInNghi_Load(object sender, EventArgs e)
        {
            // Thiết lập ngày bắt đầu là ngày mai, ngày vào làm lại là ngày kia
            dateTimePicker2_ngaybatdaunghi.Value = DateTime.Now.AddDays(1);
            dateTimePicker1_ngaydilamlai.Value = DateTime.Now.AddDays(2);
        }

        private void XInNghi_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursorPos = Cursor.Position; // Lưu vị trí chuột LÚC BẮT ĐẦU nhấn
                lastFormPos = this.Location;     // Lưu vị trí Form LÚC BẮT ĐẦU nhấn
            }
        }

        private void XInNghi_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false; // Ngừng kéo
            }
        }

        private void XInNghi_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // Tính độ lệch từ lúc nhấn đến hiện tại
                int diffX = Cursor.Position.X - lastCursorPos.X;
                int diffY = Cursor.Position.Y - lastCursorPos.Y;

                // Cập nhật vị trí Form = Vị trí cũ + Độ lệch
                this.Location = new Point(lastFormPos.X + diffX, lastFormPos.Y + diffY);
            }
        }

        private void XInNghi_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(128, 0, 128), // Tím đậm
                Color.FromArgb(0, 255, 255),   // Xanh Cyan (Neon)
                45f)) // Góc nghiêng 45 độ
            {
                using (Pen p = new Pen(brush, 3)) // Viền dày 3px cho rõ màu gradient
                {
                    e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
                }
            }
        }
    }
}
