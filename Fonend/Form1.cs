using Fonend.api.jwt;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fonend
{
    public partial class Form1 : Form
    {
        // Khai báo biến để lưu trạng thái và tọa độ
        private bool isDragging = false;
        private Point lastCursorPos;
        private Point lastFormPos;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false; // Ngừng kéo
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // Tính toán độ chênh lệch di chuyển của chuột
                int diffX = Cursor.Position.X - lastCursorPos.X;
                int diffY = Cursor.Position.Y - lastCursorPos.Y;

                // Cập nhật vị trí mới cho Form
                this.Location = new Point(lastFormPos.X + diffX, lastFormPos.Y + diffY);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursorPos = Cursor.Position; // Lưu vị trí chuột lúc bắt đầu nhấn
                lastFormPos = this.Location;    // Lưu vị trí Form lúc bắt đầu nhấn
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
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

        private void iconButton4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void iconButton4_Paint(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            Graphics g = e.Graphics;

            // 1. Khử răng cưa để viền mượt như nhung, không bị gai
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 2. Phối màu Tím tối (Dark Purple) pha chút Đen
            // Alpha = 180 (hơi trong suốt), R=45, G=0, B=85
            Color darkPurple = Color.FromArgb(180, 45, 0, 85);

            using (Pen p = new Pen(darkPurple, 2)) // Viền dày 2px cho cứng cáp
            {
                // 3. Vẽ viền bao quanh nút
                // Trừ đi 1px để viền không bị "chìm" vào mép nút
                g.DrawRectangle(p, 0, 0, btn.Width - 1, btn.Height - 1);
            }

            // 4. Mẹo: Vẽ thêm một lớp viền đen mỏng ở ngoài cùng để tạo chiều sâu
            using (Pen shadowPen = new Pen(Color.FromArgb(50, 0, 0, 0), 1))
            {
                g.DrawRectangle(shadowPen, 1, 1, btn.Width - 3, btn.Height - 3);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo class API
            AuthAPI auth = new AuthAPI();

            // 2. Gọi hàm Login
            var result = await auth.LoginAsync(textBox1_email.Text, textBox2_matkhau.Text);

            // 3. Kiểm tra kết quả
            if (result.Success)
            {
                Form nextForm;

                // PHÂN QUYỀN TẠI ĐÂY
                // Kiểm tra RoleName trả về từ Server (Lưu ý: Viết đúng hoa thường như Server trả về)
                if (result.RoleName == "Admin")
                {
                    // Nếu là Admin -> Vào trang quản trị
                    nextForm = new Fonend.admin.screen.Admin();
                }
                else
                {
                    // Nếu là Nhân viên (hoặc các quyền khác) -> Vào trang chức năng
                    nextForm = new Fonend.Screen.chucnang.chucnang();
                }

                // 4. Thiết lập vị trí để chuyển trang mượt mà
                nextForm.StartPosition = FormStartPosition.Manual;
                nextForm.Location = this.Location;

                // 5. Hiển thị Form mới và ẩn Form đăng nhập
                nextForm.Show();
                this.Hide();
            }
            else
            {
                // Nếu sai: Hiện lý do (ví dụ: Sai mật khẩu)
                MessageBox.Show(result.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Phải ghi đầy đủ Namespace để máy tính không bị "lú" giữa 2 cái Form1
            Fonend.Screen.login_register.dangky frm = new Fonend.Screen.login_register.dangky();

            // Đặt vị trí cho khớp
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = this.Location;

            // Hiện nó lên
            frm.Show();

            // Ẩn thằng cũ
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
