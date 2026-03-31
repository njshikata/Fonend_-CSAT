using Fonend.api.Attendance;
using Fonend.api.info;
using Microsoft.Web.WebView2.Core; // Để dùng các event của WebView2
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; // Bắt buộc phải có cái này!
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fonend.Screen.chucnang
{
    public partial class chucnang : Form
    {
        // Khai báo biến để lưu trạng thái và tọa độ
        private bool isDragging = false;
        private Point lastCursorPos;
        private Point lastFormPos;

        private MonthlyStatsResult _currentStats;
        public chucnang()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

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

        private void groupBox3_Paint(object sender, PaintEventArgs e)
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
        // Thêm hàm này vào trong class chucnang
        private void PushAttendanceToWeb()
        {
            // Giả sử đây là dữ liệu bạn lấy từ API chấm công về
            // Bạn có thể sửa logic này để map với data thật của bạn
            var mockEvents = new[]
                    {
                new { title = "Đủ", start = "2026-03-25", className = "event-du" },
                new { title = "Muộn", start = "2026-03-26", className = "event-muon" },
                new { title = "Nghỉ", start = "2026-03-27", className = "event-nghi" },
                new { title = "Đủ", start = "2026-03-28", className = "event-du" }
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(mockEvents);

            // Gửi sang web
            if (webView21_lich.CoreWebView2 != null)
            {
                webView21_lich.CoreWebView2.PostWebMessageAsJson(json);
            }
        }

        private async void chucnang_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadProfileData();
                await webView21_lich.EnsureCoreWebView2Async();

                string path = Path.Combine(Application.StartupPath, "Screen", "chucnang", "index.html");
                if (!File.Exists(path)) path = Path.Combine(Application.StartupPath, "index.html");

                if (File.Exists(path))
                {
                    webView21_lich.CoreWebView2.Navigate("file:///" + path.Replace("\\", "/"));

                    // Đợi web load xong hoàn toàn mới đẩy data
                    webView21_lich.NavigationCompleted += async (s, args) => {
                        if (args.IsSuccess)
                        {
                            await RefreshAttendanceData();
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo Form: " + ex.Message);
            }
        }
        // Hàm này để tải dữ liệu thật từ API và đẩy lên lịch
        private async Task RefreshAttendanceData()
        {
            try
            {
                // Gọi API bằng Task.Run để tránh deadlock
                _currentStats = await Task.Run(() => _attendanceApi.GetStatsAsync(DateTime.Now.Month, DateTime.Now.Year));

                if (_currentStats != null)
                {
                    // Invoke về luồng UI để update lịch
                    this.Invoke(new Action(() => {
                        UpdateCalendarWithStats(_currentStats);
                    }));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tải dữ liệu chấm công: " + ex.Message);
            }
        }
        private async Task LoadProfileData()
        {
            try
            {
                ProfileAPI api = new ProfileAPI();
                var profile = await api.GetMyProfileAsync();

                if (profile != null)
                {
                    label2_namechinh.Text = profile.FullName;
                    // Gán dữ liệu lên 15 label bạn đã tạo
                    label21_id.Text = profile.Id.ToString();
                    label22_hovaten.Text = profile.FullName;
                    label23_email.Text = profile.Email;
                    label24_sodienthoai.Text = profile.Phone;
                    label25_cccd.Text = profile.CitizenId;
                    label26_ngaysinh.Text = profile.Dob;
                    label27_gioiyinh.Text = profile.Gender;
                    label28_diachithuongchu.Text = profile.Address;
                    label29_chucvu.Text = profile.Position;
                    label30_tenpphongban.Text = profile.DepartmentName;
                    label31_quyenhanghethong.Text = profile.RoleName;
                    label32_ngayvaolam.Text = profile.JoinDate;
                    label33_sotaikhoannganhang.Text = profile.BankAccount;
                    label34_tennganhang.Text = profile.BankName;
                    label35_masothuecanhan.Text = profile.TaxId;
                }
                else
                {
                    MessageBox.Show("Không thể lấy dữ liệu profile!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị hồ sơ: " + ex.Message);
            }
        }

        private void chucnang_Paint(object sender, PaintEventArgs e)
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

        private void chucnang_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursorPos = Cursor.Position; // Lưu vị trí chuột lúc bắt đầu nhấn
                lastFormPos = this.Location;    // Lưu vị trí Form lúc bắt đầu nhấn
            }
        }

        private void chucnang_MouseMove(object sender, MouseEventArgs e)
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

        private void chucnang_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false; // Ngừng kéo
            }
        }

        private void label21_id_Click(object sender, EventArgs e)
        {

        }

        private void label22_hovaten_Click(object sender, EventArgs e)
        {

        }

        private void label23_email_Click(object sender, EventArgs e)
        {

        }

        private void label24_sodienthoai_Click(object sender, EventArgs e)
        {

        }

        private void label25_cccd_Click(object sender, EventArgs e)
        {

        }

        private void label26_ngaysinh_Click(object sender, EventArgs e)
        {

        }

        private void label27_gioiyinh_Click(object sender, EventArgs e)
        {

        }

        private void label28_diachithuongchu_Click(object sender, EventArgs e)
        {

        }

        private void label29_chucvu_Click(object sender, EventArgs e)
        {

        }

        private void label30_tenpphongban_Click(object sender, EventArgs e)
        {

        }

        private void label31_quyenhanghethong_Click(object sender, EventArgs e)
        {

        }

        private void label32_ngayvaolam_Click(object sender, EventArgs e)
        {

        }

        private void label33_sotaikhoannganhang_Click(object sender, EventArgs e)
        {

        }

        private void label34_tennganhang_Click(object sender, EventArgs e)
        {

        }

        private void label35_masothuecanhan_Click(object sender, EventArgs e)
        {

        }

        private void webView21_lich_Click(object sender, EventArgs e)
        {

        }

        private void webView21_lich_WebMessageReceived(object sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            string jsonRaw = e.WebMessageAsJson;
            dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonRaw);

            if (data.action == "DATE_CLICKED")
            {
                string selectedDate = data.date; // Định dạng yyyy-MM-dd từ JS gửi về

                // Chuyển sang dd/MM/yyyy để tìm trong dữ liệu C#
                DateTime dtClicked = DateTime.Parse(selectedDate);
                string searchDate = dtClicked.ToString("dd/MM/yyyy");

                // 1. Tìm trong danh sách đi làm
                var dayDetail = _currentStats?.AttendanceDetails?.FirstOrDefault(x => x.Date == searchDate);

                if (dayDetail != null)
                {
                    string info = $"--- CHI TIẾT NGÀY {searchDate} ---\n\n" +
                                  $"Trạng thái: {dayDetail.Status}\n" +
                                  $"Giờ vào: {dayDetail.CheckIn}\n" +
                                  $"Giờ ra: {dayDetail.CheckOut ?? "Chưa kết ca"}\n" +
                                  $"--------------------------\n" +
                                  $"Giờ làm chính: {dayDetail.WorkHours}h\n" +
                                  $"Giờ tăng ca: {dayDetail.OTHours}h";

                    MessageBox.Show(info, "Thông tin chấm công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                // 2. Nếu không thấy, kiểm tra xem có phải ngày nghỉ không
                else if (_currentStats?.AbsentDetails?.Contains(searchDate) == true)
                {
                    MessageBox.Show($"Ngày {searchDate} bạn không có dữ liệu chấm công (Vắng mặt).",
                                    "Thông báo nghỉ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Ngày {searchDate} chưa có dữ liệu.", "Thông tin");
                }
            }
        }
        private readonly AttendanceApi _attendanceApi = new AttendanceApi();
        private async void iconButton1_chamcong_Click(object sender, EventArgs e)
        {
            try
            {
                // Vô hiệu hóa nút để tránh người dùng nhấn nhiều lần khi đang đợi server
                iconButton1_chamcong.Enabled = false;

                // Gọi API Check-in
                ActionActionResult result = await _attendanceApi.CheckInAsync();

                if (result.IsSuccess)
                {
                    MessageBox.Show($"{result.Message}\nGiờ ghi nhận: {result.RecordedTime}",
                                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // (Tùy chọn) Gọi hàm load lại lịch sử nếu có DataGridView trên Form
                    // await LoadAttendanceHistory(); 
                }
                else
                {
                    MessageBox.Show(result.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Mở lại nút sau khi xử lý xong
                iconButton1_chamcong.Enabled = true;
            }
        }

        private async void iconButton2_ketca_Click(object sender, EventArgs e)
        {
            try
            {
                iconButton2_ketca.Enabled = false; // Mờ nút
                iconButton2_ketca.Text = "Đang xử lý...";

                // Gọi API lần 1
                var result = await Task.Run(() => _attendanceApi.CheckOutAsync(confirm: false));

                if (result == null) return;

                if (!result.IsSuccess && result.Message == "ALREADY_CHECKED_OUT")
                {
                    var dr = MessageBox.Show(
                        $"Hệ thống ghi nhận bạn đã kết ca lúc {result.RecordedTime}.\nBạn có muốn cập nhật giờ mới nhất không?",
                        "Xác nhận tăng ca", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        // Gọi API lần 2
                        var updateResult = await Task.Run(() => _attendanceApi.CheckOutAsync(confirm: true));
                        if (updateResult.IsSuccess)
                        {
                            MessageBox.Show(updateResult.Message, "Thành công");
                            PushAttendanceToWeb();
                        }
                    }
                }
                else if (result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Thành công");
                    PushAttendanceToWeb();
                }
                else
                {
                    MessageBox.Show(result.Message, "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                iconButton2_ketca.Enabled = true;
                iconButton2_ketca.Text = "Kết Ca";
            }
        }

        private async void iconButton5_Click(object sender, EventArgs e)
        {
            try
            {
                iconButton5.Enabled = false;
                Cursor = Cursors.WaitCursor;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;

                var stats = await _attendanceApi.GetStatsAsync(currentMonth, currentYear);

                if (stats != null)
                {
                    UpdateCalendarWithStats(stats);

                    // Hiển thị báo cáo chi tiết hơn bao gồm giờ làm và OT
                    string summary = $"--- BÁO CÁO CHI TIẾT THÁNG {currentMonth} ---\n\n" +
                                     $"• Công chuẩn: {stats.Summary.TotalStandardDays} ngày\n" +
                                     $"• Thực tế làm: {stats.Summary.ActualWorkDays} ngày\n" +
                                     $"• Số ngày nghỉ: {stats.Summary.AbsentDays} ngày\n" +
                                     $"----------------------------------\n" +
                                     $"• TỔNG GIỜ LÀM: {stats.Summary.TotalWorkHours:N2} giờ\n" +
                                     $"• TỔNG GIỜ TĂNG CA: {stats.Summary.TotalOTHours:N2} giờ\n\n" +
                                     $"(Đi muộn: {stats.Summary.LateDays} buổi)";

                    MessageBox.Show(summary, "Thống kê chấm công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                iconButton5.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
        // Sửa lại hàm này để dùng data thật từ stats
        private void UpdateCalendarWithStats(dynamic stats)
        {
            if (webView21_lich.CoreWebView2 == null) return;

            try
            {
                var events = new List<object>();

                // 1. Nhúng ngày đi làm (Xanh/Vàng/Tím)
                foreach (var d in stats.AttendanceDetails)
                {
                    if (DateTime.TryParseExact((string)d.Date, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dt))
                    {
                        events.Add(new
                        {
                            title = (string)d.Status == "On Time" ? "Đủ" : ((string)d.Status == "Late" ? "Muộn" : "T.Ca"),
                            start = dt.ToString("yyyy-MM-dd"),
                            className = (string)d.Status == "On Time" ? "event-du" : ((string)d.Status == "Late" ? "event-muon" : "event-overtime")
                        });
                    }
                }

                // 2. Nhúng ngày nghỉ CÓ PHÉP (Màu tím nhạt hoặc xanh lam - Ông tự định nghĩa class này)
                if (stats.LeaveDetails != null)
                {
                    foreach (string dateStr in stats.LeaveDetails)
                    {
                        if (DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dt))
                            events.Add(new { title = "Nghỉ Phép", start = dt.ToString("yyyy-MM-dd"), className = "event-overtime" });
                    }
                }

                // 3. Nhúng ngày VẮNG (Đỏ)
                foreach (string dateStr in stats.AbsentDetails)
                {
                    if (DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dt))
                        events.Add(new { title = "Nghỉ", start = dt.ToString("yyyy-MM-dd"), className = "event-nghi" });
                }

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(events);

                // Dùng Invoke để đảm bảo không crash khi gọi từ Thread khác
                this.Invoke(new Action(() => {
                    webView21_lich.CoreWebView2.PostWebMessageAsJson(json);
                }));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi vẽ lịch: " + ex.Message);
            }
        }

        private async void iconButton3_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form Xin Nghỉ (Nhớ trỏ đúng Namespace của nó)
            // Nếu form nằm trong thư mục formLeave, hãy thêm: using Fonend.Screen.formLeave;
            using (Fonend.Screen.formLeave.XInNghi frm = new Fonend.Screen.formLeave.XInNghi())
            {
                // 2. Hiển thị form dưới dạng cửa sổ con (Modal)
                // Nó sẽ không đóng form cũ, chỉ hiện đè lên trên
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // 3. Nếu trong form Xin Nghỉ ông đã gán DialogResult = OK khi gửi thành công
                    // Thì ở đây ta gọi hàm load lại dữ liệu để cái lịch WebView2 cập nhật ô màu Tím/Đỏ
                    await RefreshAttendanceData();

                    // Thông báo nhẹ cái cho nó rực rỡ
                    Console.WriteLine("Đã cập nhật lại lịch sau khi gửi đơn.");
                }
            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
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
    }
}
