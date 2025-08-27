namespace GiaTienSport
{
    partial class frm_Home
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.uiPanel5 = new Sunny.UI.UIPanel();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.uiLabel9 = new Sunny.UI.UILabel();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.uiAvatar2 = new Sunny.UI.UIAvatar();
            this.lblTongSanPham = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.pnTongTien = new Sunny.UI.UIPanel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.uiPanel3 = new Sunny.UI.UIPanel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.lblDoanhThuHomNay = new Sunny.UI.UILabel();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblSoLuongNhanVien = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.lblTime = new System.Windows.Forms.Label();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.uiPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.uiPanel1.SuspendLayout();
            this.pnTongTien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.uiPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.uiPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // uiPanel5
            // 
            this.uiPanel5.Controls.Add(this.chartDoanhThu);
            this.uiPanel5.Controls.Add(this.uiLabel9);
            this.uiPanel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiPanel5.Location = new System.Drawing.Point(15, 148);
            this.uiPanel5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel5.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel5.Name = "uiPanel5";
            this.uiPanel5.Size = new System.Drawing.Size(562, 391);
            this.uiPanel5.TabIndex = 16;
            this.uiPanel5.Text = null;
            this.uiPanel5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartDoanhThu
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Location = new System.Drawing.Point(13, 63);
            this.chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDoanhThu.Series.Add(series1);
            this.chartDoanhThu.Size = new System.Drawing.Size(516, 301);
            this.chartDoanhThu.TabIndex = 14;
            this.chartDoanhThu.Text = "chart1";
            // 
            // uiLabel9
            // 
            this.uiLabel9.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel9.Location = new System.Drawing.Point(7, 14);
            this.uiLabel9.Name = "uiLabel9";
            this.uiLabel9.Size = new System.Drawing.Size(386, 46);
            this.uiLabel9.TabIndex = 12;
            this.uiLabel9.Text = "Thống kê tổng quát";
            // 
            // uiPanel1
            // 
            this.uiPanel1.Controls.Add(this.lblVaiTro);
            this.uiPanel1.Controls.Add(this.lblTen);
            this.uiPanel1.Controls.Add(this.uiAvatar2);
            this.uiPanel1.FillColor = System.Drawing.SystemColors.ActiveCaption;
            this.uiPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiPanel1.Location = new System.Drawing.Point(15, 14);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Size = new System.Drawing.Size(341, 116);
            this.uiPanel1.TabIndex = 18;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblVaiTro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaiTro.ForeColor = System.Drawing.Color.White;
            this.lblVaiTro.Location = new System.Drawing.Point(113, 60);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(216, 27);
            this.lblVaiTro.TabIndex = 2;
            this.lblVaiTro.Text = "Vai Trò: quản lý";
            this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTen
            // 
            this.lblTen.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTen.ForeColor = System.Drawing.Color.White;
            this.lblTen.Location = new System.Drawing.Point(114, 29);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(220, 27);
            this.lblTen.TabIndex = 1;
            this.lblTen.Text = "Nguyễn Trung Nguyên";
            this.lblTen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiAvatar2
            // 
            this.uiAvatar2.AvatarSize = 90;
            this.uiAvatar2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.uiAvatar2.FillColor = System.Drawing.SystemColors.Control;
            this.uiAvatar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiAvatar2.Location = new System.Drawing.Point(9, 11);
            this.uiAvatar2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiAvatar2.Name = "uiAvatar2";
            this.uiAvatar2.RectSize = 2;
            this.uiAvatar2.Size = new System.Drawing.Size(109, 92);
            this.uiAvatar2.SymbolSize = 70;
            this.uiAvatar2.TabIndex = 0;
            this.uiAvatar2.Text = "uiAvatar2";
            // 
            // lblTongSanPham
            // 
            this.lblTongSanPham.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.lblTongSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSanPham.ForeColor = System.Drawing.Color.White;
            this.lblTongSanPham.Location = new System.Drawing.Point(23, 41);
            this.lblTongSanPham.Name = "lblTongSanPham";
            this.lblTongSanPham.Size = new System.Drawing.Size(76, 39);
            this.lblTongSanPham.TabIndex = 1;
            this.lblTongSanPham.Text = "1999";
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.uiLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(11, 18);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(110, 23);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "Tổng sản phẩm";
            // 
            // pnTongTien
            // 
            this.pnTongTien.Controls.Add(this.pictureBox4);
            this.pnTongTien.Controls.Add(this.lblTongSanPham);
            this.pnTongTien.Controls.Add(this.uiLabel1);
            this.pnTongTien.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.pnTongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.pnTongTien.Location = new System.Drawing.Point(598, 148);
            this.pnTongTien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnTongTien.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnTongTien.Name = "pnTongTien";
            this.pnTongTien.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.pnTongTien.Size = new System.Drawing.Size(247, 124);
            this.pnTongTien.TabIndex = 19;
            this.pnTongTien.Text = null;
            this.pnTongTien.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.pictureBox4.Image = global::GiaTienSport.Properties.Resources.product_manager;
            this.pictureBox4.Location = new System.Drawing.Point(123, 17);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(109, 93);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 2;
            this.pictureBox4.TabStop = false;
            // 
            // uiPanel3
            // 
            this.uiPanel3.Controls.Add(this.pictureBox3);
            this.uiPanel3.Controls.Add(this.lblDoanhThuHomNay);
            this.uiPanel3.Controls.Add(this.uiLabel7);
            this.uiPanel3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.uiPanel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiPanel3.Location = new System.Drawing.Point(598, 415);
            this.uiPanel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel3.Name = "uiPanel3";
            this.uiPanel3.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.uiPanel3.Size = new System.Drawing.Size(247, 124);
            this.uiPanel3.TabIndex = 8;
            this.uiPanel3.Text = null;
            this.uiPanel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.pictureBox3.Image = global::GiaTienSport.Properties.Resources.growth;
            this.pictureBox3.Location = new System.Drawing.Point(134, 17);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(98, 93);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // lblDoanhThuHomNay
            // 
            this.lblDoanhThuHomNay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.lblDoanhThuHomNay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThuHomNay.ForeColor = System.Drawing.Color.White;
            this.lblDoanhThuHomNay.Location = new System.Drawing.Point(6, 47);
            this.lblDoanhThuHomNay.Name = "lblDoanhThuHomNay";
            this.lblDoanhThuHomNay.Size = new System.Drawing.Size(122, 39);
            this.lblDoanhThuHomNay.TabIndex = 1;
            this.lblDoanhThuHomNay.Text = "1999";
            // 
            // uiLabel7
            // 
            this.uiLabel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.uiLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLabel7.ForeColor = System.Drawing.Color.White;
            this.uiLabel7.Location = new System.Drawing.Point(3, 18);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(134, 23);
            this.uiLabel7.TabIndex = 0;
            this.uiLabel7.Text = "Doanh thu hôm nay";
            // 
            // uiPanel2
            // 
            this.uiPanel2.Controls.Add(this.pictureBox1);
            this.uiPanel2.Controls.Add(this.lblSoLuongNhanVien);
            this.uiPanel2.Controls.Add(this.uiLabel3);
            this.uiPanel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.uiPanel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiPanel2.Location = new System.Drawing.Point(598, 282);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.uiPanel2.Size = new System.Drawing.Size(247, 124);
            this.uiPanel2.TabIndex = 20;
            this.uiPanel2.Text = null;
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.pictureBox1.Image = global::GiaTienSport.Properties.Resources.staff;
            this.pictureBox1.Location = new System.Drawing.Point(137, 18);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(95, 93);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // lblSoLuongNhanVien
            // 
            this.lblSoLuongNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.lblSoLuongNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongNhanVien.ForeColor = System.Drawing.Color.White;
            this.lblSoLuongNhanVien.Location = new System.Drawing.Point(22, 47);
            this.lblSoLuongNhanVien.Name = "lblSoLuongNhanVien";
            this.lblSoLuongNhanVien.Size = new System.Drawing.Size(76, 39);
            this.lblSoLuongNhanVien.TabIndex = 1;
            this.lblSoLuongNhanVien.Text = "1999";
            // 
            // uiLabel3
            // 
            this.uiLabel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(214)))));
            this.uiLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLabel3.ForeColor = System.Drawing.Color.White;
            this.uiLabel3.Location = new System.Drawing.Point(6, 18);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(125, 23);
            this.uiLabel3.TabIndex = 0;
            this.uiLabel3.Text = "Số lượng nhân viên";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Location = new System.Drawing.Point(41, 11);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(71, 26);
            this.lblTime.TabIndex = 21;
            this.lblTime.Text = "label3";
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.panel1.Controls.Add(this.pictureBox5);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblDate);
            this.panel1.Controls.Add(this.lblTime);
            this.panel1.Location = new System.Drawing.Point(697, 14);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(184, 87);
            this.panel1.TabIndex = 22;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::GiaTienSport.Properties.Resources.date;
            this.pictureBox5.Location = new System.Drawing.Point(10, 51);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(22, 22);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 23;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::GiaTienSport.Properties.Resources.clock_white;
            this.pictureBox2.Location = new System.Drawing.Point(9, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(25, 25);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 23;
            this.pictureBox2.TabStop = false;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(41, 49);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(71, 26);
            this.lblDate.TabIndex = 21;
            this.lblDate.Text = "label3";
            // 
            // frm_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(873, 552);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.uiPanel2);
            this.Controls.Add(this.uiPanel3);
            this.Controls.Add(this.pnTongTien);
            this.Controls.Add(this.uiPanel1);
            this.Controls.Add(this.uiPanel5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Home";
            this.Text = "frm_Home";
            this.Load += new System.EventHandler(this.frm_Home_Load);
            this.uiPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.uiPanel1.ResumeLayout(false);
            this.pnTongTien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.uiPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.uiPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UIPanel uiPanel5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private Sunny.UI.UILabel uiLabel9;
        private Sunny.UI.UIPanel uiPanel1;
        public System.Windows.Forms.Label lblVaiTro;
        public System.Windows.Forms.Label lblTen;
        private Sunny.UI.UIAvatar uiAvatar2;
        private Sunny.UI.UILabel lblTongSanPham;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIPanel pnTongTien;
        private System.Windows.Forms.PictureBox pictureBox4;
        private Sunny.UI.UIPanel uiPanel3;
        private System.Windows.Forms.PictureBox pictureBox3;
        private Sunny.UI.UILabel lblDoanhThuHomNay;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UIPanel uiPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Sunny.UI.UILabel lblSoLuongNhanVien;
        private Sunny.UI.UILabel uiLabel3;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}