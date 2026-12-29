using System;
using System.IO;
using System.Windows.Forms;

namespace NT106.R14._1_Lab02_25521926
{
    public partial class FormBai1 : Form
    {
        public FormBai1()
        {
            InitializeComponent();
        }

        // Sự kiện nút ĐỌC FILE
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                // Sử dụng OpenFileDialog để mở hộp thoại chọn file trên máy tính
                OpenFileDialog ofd = new OpenFileDialog();

                // Thiết lập bộ lọc chỉ hiển thị file .txt (tùy chọn)
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                // Nếu người dùng chọn file và bấm OK
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Đọc nội dung từ file được chọn bằng StreamReader và FileStream
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        using (StreamReader sr = new StreamReader(fs))
                        {
                            richTextContent.Text = sr.ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện nút GHI FILE
        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy nội dung từ RichTextBox và chuyển toàn bộ sang chữ IN HOA
                string contentUpper = richTextContent.Text.ToUpper();

                // Ghi nội dung xuống file output1.txt
                string outputPath = "output1.txt";
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.Write(contentUpper);
                    }
                }

                MessageBox.Show("Đã ghi nội dung in hoa thành công vào file output1.txt!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}