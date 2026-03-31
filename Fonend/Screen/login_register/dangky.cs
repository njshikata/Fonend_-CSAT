using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fonend.Screen.login_register
{
    public partial class dangky : Form
    {
        // Khai báo biến để lưu trạng thái và tọa độ
        private bool isDragging = false;
        private Point lastCursorPos;
        private Point lastFormPos;

        public dangky()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Thêm dòng này để test xem hàm có chạy vào đây không
                // MessageBox.Show("Đang gọi API..."); 

                var listDep = await Fonend.api.Department.DepartmentAPI.GetDepartmentNamesAsync();

                if (listDep != null && listDep.Count > 0)
                {
                    comboBox4_chucvu.DataSource = listDep;
                    comboBox4_chucvu.DisplayMember = "Name";
                    comboBox4_chucvu.ValueMember = "FakeId";
                    comboBox4_chucvu.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("API trả về danh sách rỗng!");
                }
            }
            catch (Exception ex)
            {
                // Hiện lỗi thật sự nếu sập mạng hoặc sai URL
                MessageBox.Show("Lỗi: " + ex.Message);
            }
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

        private void iconButton4_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            GroupBox gb = (GroupBox)sender;
            Graphics g = e.Graphics;

            // Khử răng cưa cho viền mịn
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // A. VẼ LỚP NỀN KÍNH MỜ (Tạo độ trong suốt cho GroupBox)
            // Alpha = 150 (0-255, càng nhỏ càng trong suốt), Màu Đen
            using (SolidBrush glassBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                // Vẽ phủ kín GroupBox bằng màu đen mờ
                g.FillRectangle(glassBrush, 0, 0, gb.Width, gb.Height);
            }

            // B. VẼ VIỀN NEON PHÁT SÁNG (Để GroupBox "nổi" lên)
            // 1. Viền ngoài phát sáng Tím mờ (Glow)
            Color glowColor = Color.FromArgb(100, 191, 0, 255); // Tím Neon mờ
            using (Pen pGlow = new Pen(glowColor, 4)) // Viền dày 4px
            {
                g.DrawRectangle(pGlow, 2, 2, gb.Width - 4, gb.Height - 4);
            }

            // 2. Viền trong sắc nét Trắng pha Tím (Border)
            Color borderColor = Color.FromArgb(200, 255, 255, 255); // Trắng trong
            using (Pen pBorder = new Pen(borderColor, 1)) // Viền mảnh 1px
            {
                g.DrawRectangle(pBorder, 0, 0, gb.Width - 1, gb.Height - 1);
            }
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            // 1. Kiểm tra nhanh xem có bỏ trống mấy ô quan trọng không
            if (string.IsNullOrEmpty(textBox2_email.Text) || string.IsNullOrEmpty(textBox3_matkhau.Text))
            {
                MessageBox.Show("Email và Mật khẩu là bắt buộc nhé Khải!", "Nhắc nhở");
                return;
            }

            try
            {
                // 2. Gom dữ liệu từ giao diện vào Object Request
                var regData = new Fonend.api.login_register.register.RegisterRequest
                {
                    FullName = textBox1_hovaten.Text,
                    Email = textBox2_email.Text,
                    Password = textBox3_matkhau.Text,
                    Phone = textBox4_sodienthoai.Text,
                    CitizenId = textBox5_CCCD.Text,
                    Address = comboBox3_diachi.Text,
                    BankAccount = textBox7_stknganhang.Text,
                    Position = comboBox4_chucvu.Text, // Chức vụ

                    // Lấy từ ComboBox (Giới tính, Ngân hàng...)
                    Gender = comboBox1.Text,
                    BankName = comboBox2_tennganhang.Text,

                    // Lấy FakeId phòng ban (Cái này cực quan trọng)
                    // Lưu ý: Nếu DTO bên Backend đã đổi sang string để nhận Caesar thì để nguyên .ToString()
                    // Nếu DTO vẫn để int thì ông phải Parse nó (nhưng nên để string như anh em mình bàn nãy)
                    DepartmentId = comboBox4_chucvu.SelectedValue != null ?
                                   int.Parse(comboBox4_chucvu.SelectedValue.ToString()) : 0,

                    // Ngày sinh (Nếu ông có DateTimePicker thì lấy .Value, không thì lấy mặc định)
                    Dob = DateTime.Now // Thay bằng dtp_ngaysinh.Value nếu có control nhé
                };

                // 3. Khóa nút lại cho đỡ bấm nhầm nhiều lần
                button1.Enabled = false;
                button1.Text = "Đang xử lý...";

                // 4. Gọi API qua class AuthAPI ông vừa viết
                var authApi = new Fonend.api.jwt.AuthAPI();
                var response = await authApi.RegisterAsync(regData);

                // 5. Check kết quả trả về
                if (response != null && response.Success)
                {
                    MessageBox.Show("Ngon rồi! Đăng ký thành công.", "Thông báo");

                    // Thành công thì chuyển về trang Login cho người ta đăng nhập
                    // Giả sử ông có hàm chuyển trang nãy:
                    Form1 frmMain = new Form1();
                    frmMain.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Thất bại: " + (response?.Message ?? "Lỗi không xác định"), "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
            finally
            {
                // Mở lại nút sau khi xong
                button1.Enabled = true;
                button1.Text = "ĐĂNG KÝ";
            }
        }

        private void textBox13_diachi_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_chucvu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_hovaten_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_matkhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_sodienthoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_CCCD_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_stknganhang_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 1. Khởi tạo Form Đăng nhập (Form chính)
            // Vì Form1 nằm ở namespace Fonend nên gọi trực tiếp
            Fonend.Form1 frmLogin = new Fonend.Form1();

            // 2. Đè khít vị trí để không bị giật màn hình
            frmLogin.StartPosition = FormStartPosition.Manual;
            frmLogin.Location = this.Location;

            // 3. Hiện form Đăng nhập
            frmLogin.Show();

            // 4. Ẩn form Đăng ký hiện tại
            this.Hide();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
