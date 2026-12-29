using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab2_File_IO
{
    // Lớp đối tượng lưu thông tin phim và thống kê phòng vé theo yêu cầu Bài 5
    public class MovieStatisticModel
    {
        public string Title { get; set; }           // Tên phim
        public decimal StandardPrice { get; set; }   // Giá vé chuẩn
        public string Auditorium { get; set; }      // Phòng chiếu
        public int TicketsSold { get; set; }        // Số lượng vé bán ra
        public int TotalSeats { get; set; } = 100;    // Giả sử tổng số ghế mỗi phòng là 100

        public int TicketsRemaining => TotalSeats - TicketsSold; // Số lượng vé tồn
        public double SellRate => TotalSeats > 0 ? (double)TicketsSold / TotalSeats * 100 : 0; // Tỉ lệ vé bán ra (%)
        public decimal Revenue => TicketsSold * StandardPrice; // Tổng doanh thu
        public int Rank { get; set; }               // Xếp hạng doanh thu
    }

    public partial class FormBai5 : Form
    {
        private List<MovieStatisticModel> movieList = new List<MovieStatisticModel>();

        // Khai báo các control giao diện khởi tạo bằng code
        private Button btnReadInput;
        private Button btnProcess;
        private ProgressBar progressBar1;
        private Label lblStatus;
        private DataGridView dataGridView1;

        public FormBai5()
        {
            // Không gọi InitializeComponent() để tránh lỗi tìm file Designer đã xóa
            SetupCustomLayout();
        }

        // Khởi tạo giao diện bằng code thủ công an toàn tuyệt đối
        private void SetupCustomLayout()
        {
            this.Text = "Lab 2 - Bài 5: Quản lý phòng vé phiên bản số 2";
            this.Width = 900;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Nút đọc file input5.txt
            btnReadInput = new Button() { Text = "Đọc File input5.txt", Left = 20, Top = 20, Width = 150, Height = 35 };
            btnReadInput.Click += btnReadInput_Click;
            this.Controls.Add(btnReadInput);

            // Nút xử lý thống kê và xuất file output5.txt
            btnProcess = new Button() { Text = "Thống kê & Xuất File", Left = 180, Top = 20, Width = 160, Height = 35 };
            btnProcess.Click += btnProcess_Click;
            this.Controls.Add(btnProcess);

            // Nhãn trạng thái
            lblStatus = new Label() { Text = "Trạng thái: Sẵn sàng", Left = 360, Top = 28, Width = 350, Height = 25 };
            this.Controls.Add(lblStatus);

            // Thanh tiến trình ProgressBar hỗ trợ theo dõi tiến trình xuất file output5.txt
            progressBar1 = new ProgressBar() { Left = 20, Top = 70, Width = 840, Height = 25, Minimum = 0, Maximum = 100, Value = 0 };
            this.Controls.Add(progressBar1);

            // Bảng DataGridView hiển thị danh sách phim và thống kê trực quan
            dataGridView1 = new DataGridView() { Left = 20, Top = 110, Width = 840, Height = 420 };
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            this.Controls.Add(dataGridView1);
        }

        // --- SỰ KIỆN ĐỌC FILE INPUT5.TXT ---
        private void btnReadInput_Click(object sender, EventArgs e)
        {
            string filePath = "input5.txt";
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Không tìm thấy file '{filePath}' trong thư mục chương trình! Vui lòng tạo file input5.txt với cấu trúc 3 dòng/phim.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                movieList.Clear();
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string title;
                    // Đọc cấu trúc đúng yêu cầu Bài 5: Tên phim -> Giá vé chuẩn -> Phòng chiếu
                    while ((title = sr.ReadLine()) != null)
                    {
                        title = title.Trim();
                        if (string.IsNullOrEmpty(title)) continue;

                        if (!decimal.TryParse(sr.ReadLine(), out decimal price)) price = 0;
                        string auditorium = sr.ReadLine()?.Trim() ?? "Phòng 1";

                        // Giả lập số vé đã bán ngẫu nhiên từ 15 đến 95 để phục vụ tính toán
                        int sold = new Random().Next(15, 95);

                        movieList.Add(new MovieStatisticModel()
                        {
                            Title = title,
                            StandardPrice = price,
                            Auditorium = auditorium,
                            TicketsSold = sold
                        });
                    }
                }

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = movieList;
                lblStatus.Text = "Trạng thái: Đọc file thành công " + movieList.Count + " bộ phim.";
                MessageBox.Show("Đọc dữ liệu từ input5.txt thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- SỰ KIỆN XỬ LÝ THỐNG KÊ VÀ XUẤT FILE OUTPUT5.TXT KÈM PROGRESSBAR ---
        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (movieList == null || movieList.Count == 0)
            {
                MessageBox.Show("Danh sách phim đang trống! Vui lòng bấm 'Đọc File input5.txt' trước.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                lblStatus.Text = "Trạng thái: Đang xử lý thống kê...";

                // 1. Sắp xếp danh sách phim theo doanh thu từ cao xuống thấp để xếp hạng (Rank)
                var sortedMovies = movieList.OrderByDescending(m => m.Revenue).ToList();
                for (int i = 0; i < sortedMovies.Count; i++)
                {
                    sortedMovies[i].Rank = i + 1;
                }

                // 2. Cấu hình ProgressBar
                progressBar1.Minimum = 0;
                progressBar1.Maximum = sortedMovies.Count;
                progressBar1.Value = 0;

                // 3. Ghi file thống kê output5.txt
                string outputPath = "output5.txt";
                using (StreamWriter sw = new StreamWriter(outputPath))
                {
                    sw.WriteLine("==========================================================");
                    sw.WriteLine("          BẢNG THỐNG KÊ DOANH THU PHÒNG VÉ (LAB 2)        ");
                    sw.WriteLine("==========================================================\n");

                    for (int i = 0; i < sortedMovies.Count; i++)
                    {
                        var m = sortedMovies[i];
                        sw.WriteLine("Xếp hạng doanh thu : " + m.Rank);
                        sw.WriteLine("Tên phim           : " + m.Title);
                        sw.WriteLine("Phòng chiếu        : " + m.Auditorium);
                        sw.WriteLine("Giá vé chuẩn       : " + m.StandardPrice.ToString("N0") + " VNĐ");
                        sw.WriteLine("Số lượng vé bán ra : " + m.TicketsSold);
                        sw.WriteLine("Số lượng vé tồn    : " + m.TicketsRemaining);
                        sw.WriteLine("Tỉ lệ vé bán ra    : " + m.SellRate.ToString("0.02") + "%");
                        sw.WriteLine("Tổng doanh thu     : " + m.Revenue.ToString("N0") + " VNĐ");
                        sw.WriteLine(new string('-', 55));

                        // Cập nhật giá trị thanh ProgressBar theo tiến trình xuất file
                        progressBar1.Value = i + 1;
                        lblStatus.Text = "Trạng thái: Đang xuất file... (" + progressBar1.Value + "/" + sortedMovies.Count + ")";

                        System.Threading.Thread.Sleep(150);
                        Application.DoEvents();
                    }
                }

                // Hiển thị lại danh sách đã xếp hạng lên bảng
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = sortedMovies;

                lblStatus.Text = "Trạng thái: Hoàn tất xuất file output5.txt!";
                MessageBox.Show("Đã xử lý và xuất file thống kê 'output5.txt' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình xuất file: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Trạng thái: Lỗi xử lý!";
            }
        }
    }
}