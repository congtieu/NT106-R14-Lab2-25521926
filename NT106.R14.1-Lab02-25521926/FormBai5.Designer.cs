namespace NT106.R14._1_Lab02_25521926
{
    partial class FormBai5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Button btnReadInput;
            btnProcess = new Button();
            progressBar1 = new ProgressBar();
            lblStatus = new Label();
            dataGridView1 = new DataGridView();
            btnReadInput = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnReadInput
            // 
            btnReadInput.Location = new Point(371, 103);
            btnReadInput.Name = "btnReadInput";
            btnReadInput.Size = new Size(94, 29);
            btnReadInput.TabIndex = 0;
            btnReadInput.Text = "Đọc File Input";
            btnReadInput.UseVisualStyleBackColor = true;
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(563, 103);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(94, 29);
            btnProcess.TabIndex = 1;
            btnProcess.Text = "Thống kê & Xuất File";
            btnProcess.UseVisualStyleBackColor = true;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(30, 215);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(445, 387);
            progressBar1.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(791, 107);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(584, 323);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(702, 299);
            dataGridView1.TabIndex = 4;
            // 
            // FormBai5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1709, 858);
            Controls.Add(dataGridView1);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(btnProcess);
            Controls.Add(btnReadInput);
            Name = "FormBai5";
            Text = "FormBai5";
            Load += FormBai5_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProcess;
        private ProgressBar progressBar1;
        private Label lblStatus;
        private DataGridView dataGridView1;
    }
}