using Lab2_File_IO;

namespace NT106.R14._1_Lab02_25521926
{
    public partial class Lab02main : Form
    {
        public Lab02main()
        {
            InitializeComponent();
        }
        private void btnBai1_Click(object sender, EventArgs e)
        {
            FormBai1 form1 = new FormBai1();
            form1.Show();
        }


        private void btnBai2_Click_1(object sender, EventArgs e)
        {
            FormBai2 form2 = new FormBai2();
            form2.Show();
        }
        private void btnBai3_Click(object sender, EventArgs e)
        {
            FormBai3 form3 = new FormBai3();
            form3.Show();
        }

        private void btnBai3_Click_1(object sender, EventArgs e)
        {
            FormBai3 form3 = new FormBai3();
            form3.Show();
        }

        private void btnBai4_Click(object sender, EventArgs e)
        {

        }

        private void btnBai5_Click(object sender, EventArgs e)
        {
            Form5 frm5 = new Form5();
            frm5.ShowDialog();
        }
    }
}
