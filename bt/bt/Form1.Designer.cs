namespace bt
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblAppPass = new Label();
            txtAppPass = new TextBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblBody = new Label();
            txtBody = new TextBox();
            btnChonFile = new Button();
            lblFile = new Label();
            btnGui = new Button();
            lblLog = new Label();
            txtLog = new TextBox();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblFrom.Location = new Point(24, 19);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(99, 19);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ (Gmail):";
            // 
            // txtFrom
            // 
            txtFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFrom.Font = new Font("Times New Roman", 10.2F);
            txtFrom.Location = new Point(207, 16);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(743, 27);
            txtFrom.TabIndex = 1;
            // 
            // lblAppPass
            // 
            lblAppPass.AutoSize = true;
            lblAppPass.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblAppPass.Location = new Point(24, 54);
            lblAppPass.Name = "lblAppPass";
            lblAppPass.Size = new Size(156, 19);
            lblAppPass.TabIndex = 2;
            lblAppPass.Text = "Mật khẩu ứng dụng:";
            // 
            // txtAppPass
            // 
            txtAppPass.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAppPass.Font = new Font("Times New Roman", 10.2F);
            txtAppPass.Location = new Point(207, 50);
            txtAppPass.Name = "txtAppPass";
            txtAppPass.PlaceholderText = "16 ký tự App Password (không dấu cách)";
            txtAppPass.Size = new Size(743, 27);
            txtAppPass.TabIndex = 3;
            txtAppPass.UseSystemPasswordChar = true;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblTo.Location = new Point(24, 87);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(44, 19);
            lblTo.TabIndex = 4;
            lblTo.Text = "Đến:";
            // 
            // txtTo
            // 
            txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTo.Font = new Font("Times New Roman", 10.2F);
            txtTo.Location = new Point(207, 85);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(743, 27);
            txtTo.TabIndex = 5;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblSubject.Location = new Point(24, 122);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(69, 19);
            lblSubject.TabIndex = 6;
            lblSubject.Text = "Tiêu đề:";
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Font = new Font("Times New Roman", 10.2F);
            txtSubject.Location = new Point(207, 118);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(743, 27);
            txtSubject.TabIndex = 7;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblBody.Location = new Point(24, 155);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(82, 19);
            lblBody.TabIndex = 8;
            lblBody.Text = "Nội dung:";
            // 
            // txtBody
            // 
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.Font = new Font("Times New Roman", 10.2F);
            txtBody.Location = new Point(207, 153);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(743, 105);
            txtBody.TabIndex = 9;
            // 
            // btnChonFile
            // 
            btnChonFile.BackColor = Color.FromArgb(192, 255, 255);
            btnChonFile.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChonFile.Location = new Point(207, 268);
            btnChonFile.Name = "btnChonFile";
            btnChonFile.Size = new Size(200, 32);
            btnChonFile.TabIndex = 10;
            btnChonFile.Text = "Chọn tệp đính kèm";
            btnChonFile.UseVisualStyleBackColor = false;
            btnChonFile.Click += btnChonFile_Click;
            // 
            // lblFile
            // 
            lblFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFile.AutoEllipsis = true;
            lblFile.Font = new Font("Times New Roman", 10.2F);
            lblFile.Location = new Point(419, 275);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(381, 22);
            lblFile.TabIndex = 11;
            lblFile.Text = "Chưa chọn tệp";
            // 
            // btnGui
            // 
            btnGui.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGui.BackColor = Color.FromArgb(192, 255, 255);
            btnGui.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGui.Location = new Point(812, 268);
            btnGui.Name = "btnGui";
            btnGui.Size = new Size(138, 32);
            btnGui.TabIndex = 12;
            btnGui.Text = "Gửi";
            btnGui.UseVisualStyleBackColor = false;
            btnGui.Click += btnGui_Click;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new Font("Times New Roman", 10.2F);
            lblLog.Location = new Point(24, 312);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(155, 19);
            lblLog.TabIndex = 13;
            lblLog.Text = "Log giao thức SMTP:";
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.BackColor = Color.White;
            txtLog.Font = new Font("Consolas", 9.5F);
            txtLog.Location = new Point(24, 334);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(924, 235);
            txtLog.TabIndex = 14;
            txtLog.WordWrap = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(976, 589);
            Controls.Add(txtLog);
            Controls.Add(lblLog);
            Controls.Add(btnGui);
            Controls.Add(lblFile);
            Controls.Add(btnChonFile);
            Controls.Add(txtBody);
            Controls.Add(lblBody);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(txtAppPass);
            Controls.Add(lblAppPass);
            Controls.Add(txtFrom);
            Controls.Add(lblFrom);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            MinimumSize = new Size(796, 496);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chương trình Gửi Email (SMTP)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblAppPass;
        private TextBox txtAppPass;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private TextBox txtBody;
        private Button btnChonFile;
        private Label lblFile;
        private Button btnGui;
        private Label lblLog;
        private TextBox txtLog;
    }
}
