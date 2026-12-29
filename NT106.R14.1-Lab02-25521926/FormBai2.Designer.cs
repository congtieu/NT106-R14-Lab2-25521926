namespace NT106.R14._1_Lab02_25521926
{
    partial class FormBai2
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
            rtbContent = new RichTextBox();
            tbFileName = new TextBox();
            tbSize = new TextBox();
            tbURL = new TextBox();
            tbLines = new TextBox();
            tbWords = new TextBox();
            tbChars = new TextBox();
            btnExit = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // btnRead
            // 
            btnRead.Location = new Point(434, 49);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(191, 29);
            btnRead.TabIndex = 0;
            btnRead.Text = "Read from File";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // rtbContent
            // 
            rtbContent.BackColor = SystemColors.AppWorkspace;
            rtbContent.ForeColor = SystemColors.MenuHighlight;
            rtbContent.Location = new Point(921, 115);
            rtbContent.Name = "rtbContent";
            rtbContent.Size = new Size(283, 299);
            rtbContent.TabIndex = 1;
            rtbContent.Text = "";
            // 
            // tbFileName
            // 
            tbFileName.Location = new Point(647, 115);
            tbFileName.Name = "tbFileName";
            tbFileName.ReadOnly = true;
            tbFileName.Size = new Size(125, 27);
            tbFileName.TabIndex = 2;
            // 
            // tbSize
            // 
            tbSize.Location = new Point(647, 167);
            tbSize.Name = "tbSize";
            tbSize.ReadOnly = true;
            tbSize.Size = new Size(125, 27);
            tbSize.TabIndex = 3;
            // 
            // tbURL
            // 
            tbURL.Location = new Point(647, 213);
            tbURL.Name = "tbURL";
            tbURL.ReadOnly = true;
            tbURL.Size = new Size(125, 27);
            tbURL.TabIndex = 4;
            // 
            // tbLines
            // 
            tbLines.Location = new Point(647, 262);
            tbLines.Name = "tbLines";
            tbLines.ReadOnly = true;
            tbLines.Size = new Size(125, 27);
            tbLines.TabIndex = 5;
            // 
            // tbWords
            // 
            tbWords.Location = new Point(647, 315);
            tbWords.Name = "tbWords";
            tbWords.ReadOnly = true;
            tbWords.Size = new Size(125, 27);
            tbWords.TabIndex = 6;
            // 
            // tbChars
            // 
            tbChars.Location = new Point(647, 373);
            tbChars.Name = "tbChars";
            tbChars.ReadOnly = true;
            tbChars.Size = new Size(125, 27);
            tbChars.TabIndex = 7;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Lime;
            btnExit.Location = new Point(422, 409);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(203, 29);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(499, 122);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 9;
            label1.Text = "File name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.ForeColor = SystemColors.MenuHighlight;
            label2.Location = new Point(499, 170);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 10;
            label2.Text = "Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaptionText;
            label3.ForeColor = SystemColors.MenuHighlight;
            label3.Location = new Point(499, 220);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 11;
            label3.Text = "URL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ActiveCaptionText;
            label4.ForeColor = SystemColors.MenuHighlight;
            label4.Location = new Point(499, 269);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 12;
            label4.Text = "Line count";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaptionText;
            label5.ForeColor = SystemColors.MenuHighlight;
            label5.Location = new Point(499, 322);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 13;
            label5.Text = "Words count";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ActiveCaptionText;
            label6.ForeColor = SystemColors.MenuHighlight;
            label6.Location = new Point(499, 380);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 14;
            label6.Text = "Character count";
            // 
            // FormBai2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(1375, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnExit);
            Controls.Add(tbChars);
            Controls.Add(tbWords);
            Controls.Add(tbLines);
            Controls.Add(tbURL);
            Controls.Add(tbSize);
            Controls.Add(tbFileName);
            Controls.Add(rtbContent);
            Controls.Add(btnRead);
            ForeColor = SystemColors.MenuHighlight;
            Name = "FormBai2";
            Text = "FormBai2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRead;
        private RichTextBox rtbContent;
        private TextBox tbFileName;
        private TextBox tbSize;
        private TextBox tbURL;
        private TextBox tbLines;
        private TextBox tbWords;
        private TextBox tbChars;
        private Button btnExit;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}