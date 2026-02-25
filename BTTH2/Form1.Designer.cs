namespace BTTH2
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            GioiTinh = new Label();
            label8 = new Label();
            MaSV = new TextBox();
            HoTen = new TextBox();
            NgaySinh = new DateTimePicker();
            Quequan = new ComboBox();
            Lop = new ComboBox();
            Khoa = new ComboBox();
            rbNam = new RadioButton();
            radioButton2 = new RadioButton();
            Them = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(29, 21);
            label1.Name = "label1";
            label1.Size = new Size(68, 28);
            label1.TabIndex = 0;
            label1.Text = "Mã SV";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(29, 71);
            label2.Name = "label2";
            label2.Size = new Size(71, 28);
            label2.TabIndex = 1;
            label2.Text = "Họ tên";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(365, 211);
            label3.Name = "label3";
            label3.Size = new Size(0, 28);
            label3.TabIndex = 2;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(29, 126);
            label4.Name = "label4";
            label4.Size = new Size(99, 28);
            label4.TabIndex = 3;
            label4.Text = "Ngày sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(443, 75);
            label5.Name = "label5";
            label5.Size = new Size(45, 28);
            label5.TabIndex = 4;
            label5.Text = "Lớp";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(443, 21);
            label6.Name = "label6";
            label6.Size = new Size(97, 28);
            label6.TabIndex = 5;
            label6.Text = "Quê quán";
            label6.Click += label6_Click;
            // 
            // GioiTinh
            // 
            GioiTinh.AutoSize = true;
            GioiTinh.Font = new Font("Segoe UI", 12F);
            GioiTinh.Location = new Point(29, 173);
            GioiTinh.Name = "GioiTinh";
            GioiTinh.Size = new Size(87, 28);
            GioiTinh.TabIndex = 6;
            GioiTinh.Text = "Giới tính";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(443, 126);
            label8.Name = "label8";
            label8.Size = new Size(57, 28);
            label8.TabIndex = 7;
            label8.Text = "Khoa";
            // 
            // MaSV
            // 
            MaSV.Location = new Point(145, 25);
            MaSV.Name = "MaSV";
            MaSV.Size = new Size(243, 27);
            MaSV.TabIndex = 8;
            // 
            // HoTen
            // 
            HoTen.Location = new Point(145, 71);
            HoTen.Name = "HoTen";
            HoTen.Size = new Size(243, 27);
            HoTen.TabIndex = 11;
            // 
            // NgaySinh
            // 
            NgaySinh.Location = new Point(145, 126);
            NgaySinh.Name = "NgaySinh";
            NgaySinh.Size = new Size(243, 27);
            NgaySinh.TabIndex = 15;
            // 
            // Quequan
            // 
            Quequan.FormattingEnabled = true;
            Quequan.Items.AddRange(new object[] { "Hà Nội", "Hải Phòng", "Bắc Ninh", "Đà Nẵng", "Thái Nguyên" });
            Quequan.Location = new Point(546, 25);
            Quequan.Name = "Quequan";
            Quequan.Size = new Size(151, 28);
            Quequan.TabIndex = 16;
            // 
            // Lop
            // 
            Lop.FormattingEnabled = true;
            Lop.Items.AddRange(new object[] { "64KTPM1", "64KTPM2", "64KTPM3", "64KTPM4", "64KTPM5" });
            Lop.Location = new Point(546, 75);
            Lop.Name = "Lop";
            Lop.Size = new Size(151, 28);
            Lop.TabIndex = 17;
            // 
            // Khoa
            // 
            Khoa.FormattingEnabled = true;
            Khoa.Items.AddRange(new object[] { "CNTT", "Kinh Tế", "Xây Dựng" });
            Khoa.Location = new Point(546, 130);
            Khoa.Name = "Khoa";
            Khoa.Size = new Size(151, 28);
            Khoa.TabIndex = 18;
            // 
            // rbNam
            // 
            rbNam.AutoSize = true;
            rbNam.Font = new Font("Segoe UI", 10F);
            rbNam.Location = new Point(154, 176);
            rbNam.Name = "rbNam";
            rbNam.Size = new Size(68, 27);
            rbNam.TabIndex = 19;
            rbNam.TabStop = true;
            rbNam.Text = "Nam";
            rbNam.UseVisualStyleBackColor = true;
            rbNam.CheckedChanged += rbNam_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 10F);
            radioButton2.Location = new Point(265, 176);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(54, 27);
            radioButton2.TabIndex = 20;
            radioButton2.TabStop = true;
            radioButton2.Text = "Nữ";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // Them
            // 
            Them.BackColor = Color.Silver;
            Them.Font = new Font("Segoe UI", 12F);
            Them.Location = new Point(546, 168);
            Them.Name = "Them";
            Them.Size = new Size(154, 39);
            Them.TabIndex = 21;
            Them.Text = "Thêm";
            Them.UseVisualStyleBackColor = false;
            Them.Click += Them_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dataGridView1.Location = new Point(0, 224);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(796, 226);
            dataGridView1.TabIndex = 22;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.FillWeight = 106.38298F;
            Column1.HeaderText = "Họ tên";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.FillWeight = 105.72345F;
            Column2.HeaderText = "Ngày sinh";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.FillWeight = 92.5591354F;
            Column3.HeaderText = "Giới tính";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.FillWeight = 106.972359F;
            Column4.HeaderText = "Quê quán";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.FillWeight = 93.46334F;
            Column5.HeaderText = "Lớp";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.FillWeight = 94.8987656F;
            Column6.HeaderText = "Khoa";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(795, 450);
            Controls.Add(dataGridView1);
            Controls.Add(Them);
            Controls.Add(radioButton2);
            Controls.Add(rbNam);
            Controls.Add(Khoa);
            Controls.Add(Lop);
            Controls.Add(Quequan);
            Controls.Add(NgaySinh);
            Controls.Add(HoTen);
            Controls.Add(MaSV);
            Controls.Add(label8);
            Controls.Add(GioiTinh);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Nhập thông tin sinh viên";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label GioiTinh;
        private Label label8;
        private TextBox MaSV;
        private TextBox HoTen;
        private DateTimePicker NgaySinh;
        private ComboBox Quequan;
        private ComboBox Lop;
        private ComboBox Khoa;
        private RadioButton rbNam;
        private RadioButton radioButton2;
        private Button Them;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
    }
}
