namespace NT106.R14._1_Lab02_25521926
{
    partial class FormBai3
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
            btnRead = new Button();
            richTextContent = new RichTextBox();
            SuspendLayout();
            // 
            // btnRead
            // 
            btnRead.Location = new Point(303, 43);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(227, 29);
            btnRead.TabIndex = 0;
            btnRead.Text = "ĐỌC VÀ TÍNH TOÁN";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // richTextContent
            // 
            richTextContent.Location = new Point(0, 132);
            richTextContent.Name = "richTextContent";
            richTextContent.Size = new Size(770, 320);
            richTextContent.TabIndex = 1;
            richTextContent.Text = "";
            // 
            // FormBai3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextContent);
            Controls.Add(btnRead);
            Name = "FormBai3";
            Text = "FormBai3";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRead;
        private RichTextBox richTextContent;
    }
}