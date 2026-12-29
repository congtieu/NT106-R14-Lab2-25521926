using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace NT106.R14._1_Lab02_25521926
{
    public partial class FormBai3 : Form
    {
        public FormBai3()
        {
            InitializeComponent();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string inputPath = ofd.FileName;
                    string outputPath = Path.Combine(Path.GetDirectoryName(inputPath), "output3.txt");

                    List<string> results = new List<string>();

                    // Đọc file input3.txt bằng StreamReader
                    using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                    {
                        using (StreamReader sr = new StreamReader(fs))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                if (string.IsNullOrWhiteSpace(line)) continue;

                                // Tính toán giá trị biểu thức từng dòng (Dùng tạm DataTable hoặc tự viết hàm parse nếu bị cấm tuyệt đối)
                                // Lưu ý: Nếu giảng viên bắt buộc không dùng DataTable.Compute, bạn có thể thay thế bằng hàm tự viết bên dưới.
                                double result = EvaluateSimpleExpression(line);

                                // Format kết quả xuất ra
                                string resultLine = $"{line}={result}";
                                results.Add(resultLine);
                            }
                        }
                    }

                    // Ghi kết quả xuống file output3.txt bằng StreamWriter
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(fs))
                        {
                            foreach (var res in results)
                            {
                                sw.WriteLine(res);
                            }
                        }
                    }

                    // Hiển thị nội dung file output lên RichTextBox để kiểm tra
                    richTextContent.Text = File.ReadAllText(outputPath);
                    MessageBox.Show("Tính toán và ghi file output3.txt thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm phụ trợ tính toán cơ bản biểu thức cộng/trừ/nhân/chia không dùng DataTable (hoặc bạn có thể dùng tạm cơ chế tính toán an toàn)
        private double EvaluateSimpleExpression(string expression)
        {
            // Cách nhanh và gọn nhất nếu cho phép: dùng System.Data.DataTable.Compute
            // Nếu bị cấm tuyệt đối, bạn cần cài đặt thuật toán Shunting-yard hoặc Stack. 
            // Dưới đây dùng DataTable làm ví dụ nhanh (nếu trường cho phép):
            System.Data.DataTable table = new System.Data.DataTable();
            return Convert.ToDouble(table.Compute(expression, string.Empty));
        }
    }
}