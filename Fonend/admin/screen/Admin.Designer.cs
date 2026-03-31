namespace Fonend.admin.screen
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.iconButton4 = new FontAwesome.Sharp.IconButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button5_chamcongtheothang = new System.Windows.Forms.Button();
            this.button4_chamconghomnay = new System.Windows.Forms.Button();
            this.button2_khoa = new System.Windows.Forms.Button();
            this.button3_mokhoa = new System.Windows.Forms.Button();
            this.button1_loadlaiuser = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.materialTabControl1 = new MaterialSkin.Controls.MaterialTabControl();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.materialTabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // iconButton4
            // 
            this.iconButton4.BackColor = System.Drawing.Color.Transparent;
            this.iconButton4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("iconButton4.BackgroundImage")));
            this.iconButton4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.iconButton4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.iconButton4.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton4.IconColor = System.Drawing.Color.Black;
            this.iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton4.Location = new System.Drawing.Point(790, 17);
            this.iconButton4.Name = "iconButton4";
            this.iconButton4.Size = new System.Drawing.Size(34, 30);
            this.iconButton4.TabIndex = 5;
            this.iconButton4.UseVisualStyleBackColor = false;
            this.iconButton4.Click += new System.EventHandler(this.iconButton4_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.iconButton4);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(830, 53);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(325, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Quản Lý Công Ty";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(816, 393);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "User";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(634, 358);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.button5_chamcongtheothang);
            this.groupBox3.Controls.Add(this.button4_chamconghomnay);
            this.groupBox3.Controls.Add(this.button2_khoa);
            this.groupBox3.Controls.Add(this.button3_mokhoa);
            this.groupBox3.Controls.Add(this.button1_loadlaiuser);
            this.groupBox3.Location = new System.Drawing.Point(652, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(158, 364);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Chức Năng";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(6, 255);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 37);
            this.button1.TabIndex = 6;
            this.button1.Text = "Đơn Xin Nghỉ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button5_chamcongtheothang
            // 
            this.button5_chamcongtheothang.Location = new System.Drawing.Point(6, 212);
            this.button5_chamcongtheothang.Name = "button5_chamcongtheothang";
            this.button5_chamcongtheothang.Size = new System.Drawing.Size(146, 37);
            this.button5_chamcongtheothang.TabIndex = 5;
            this.button5_chamcongtheothang.Text = "Chấm Công Tháng";
            this.button5_chamcongtheothang.UseVisualStyleBackColor = true;
            this.button5_chamcongtheothang.Click += new System.EventHandler(this.button5_chamcongtheothang_Click);
            // 
            // button4_chamconghomnay
            // 
            this.button4_chamconghomnay.Location = new System.Drawing.Point(6, 169);
            this.button4_chamconghomnay.Name = "button4_chamconghomnay";
            this.button4_chamconghomnay.Size = new System.Drawing.Size(146, 37);
            this.button4_chamconghomnay.TabIndex = 4;
            this.button4_chamconghomnay.Text = "Chấm Công Hôm Nay";
            this.button4_chamconghomnay.UseVisualStyleBackColor = true;
            this.button4_chamconghomnay.Click += new System.EventHandler(this.button4_chamconghomnay_Click);
            // 
            // button2_khoa
            // 
            this.button2_khoa.Location = new System.Drawing.Point(6, 83);
            this.button2_khoa.Name = "button2_khoa";
            this.button2_khoa.Size = new System.Drawing.Size(146, 37);
            this.button2_khoa.TabIndex = 3;
            this.button2_khoa.Text = "Khóa";
            this.button2_khoa.UseVisualStyleBackColor = true;
            this.button2_khoa.Click += new System.EventHandler(this.button2_khoa_Click);
            // 
            // button3_mokhoa
            // 
            this.button3_mokhoa.Location = new System.Drawing.Point(6, 126);
            this.button3_mokhoa.Name = "button3_mokhoa";
            this.button3_mokhoa.Size = new System.Drawing.Size(146, 37);
            this.button3_mokhoa.TabIndex = 2;
            this.button3_mokhoa.Text = "Mở Khóa";
            this.button3_mokhoa.UseVisualStyleBackColor = true;
            this.button3_mokhoa.Click += new System.EventHandler(this.button3_mokhoa_Click);
            // 
            // button1_loadlaiuser
            // 
            this.button1_loadlaiuser.Location = new System.Drawing.Point(6, 40);
            this.button1_loadlaiuser.Name = "button1_loadlaiuser";
            this.button1_loadlaiuser.Size = new System.Drawing.Size(146, 37);
            this.button1_loadlaiuser.TabIndex = 0;
            this.button1_loadlaiuser.Text = "Load Lại User";
            this.button1_loadlaiuser.UseVisualStyleBackColor = true;
            this.button1_loadlaiuser.Click += new System.EventHandler(this.button1_loadlaiuser_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(6, 46);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(640, 324);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // materialTabControl1
            // 
            this.materialTabControl1.Controls.Add(this.tabPage1);
            this.materialTabControl1.Depth = 0;
            this.materialTabControl1.Location = new System.Drawing.Point(18, 71);
            this.materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl1.Name = "materialTabControl1";
            this.materialTabControl1.SelectedIndex = 0;
            this.materialTabControl1.Size = new System.Drawing.Size(824, 419);
            this.materialTabControl1.TabIndex = 6;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(6, 298);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 37);
            this.button2.TabIndex = 7;
            this.button2.Text = "Đăng Xuất";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(854, 502);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.materialTabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Admin";
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Admin_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Admin_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Admin_MouseUp);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.materialTabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButton4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button5_chamcongtheothang;
        private System.Windows.Forms.Button button4_chamconghomnay;
        private System.Windows.Forms.Button button2_khoa;
        private System.Windows.Forms.Button button3_mokhoa;
        private System.Windows.Forms.Button button1_loadlaiuser;
        private System.Windows.Forms.GroupBox groupBox2;
        private MaterialSkin.Controls.MaterialTabControl materialTabControl1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}