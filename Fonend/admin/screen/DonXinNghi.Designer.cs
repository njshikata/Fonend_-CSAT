namespace Fonend.admin.screen
{
    partial class DonXinNghi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DonXinNghi));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.iconButton1__duyetdon = new FontAwesome.Sharp.IconButton();
            this.iconButton2_tuchoi = new FontAwesome.Sharp.IconButton();
            this.iconButton3_thoat = new FontAwesome.Sharp.IconButton();
            this.label1 = new System.Windows.Forms.Label();
            this.iconButton4_loadlaidon = new FontAwesome.Sharp.IconButton();
            this.iconButton4 = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 63);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(523, 375);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.iconButton4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 45);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.iconButton4_loadlaidon);
            this.groupBox2.Controls.Add(this.iconButton3_thoat);
            this.groupBox2.Controls.Add(this.iconButton2_tuchoi);
            this.groupBox2.Controls.Add(this.iconButton1__duyetdon);
            this.groupBox2.Location = new System.Drawing.Point(541, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(247, 375);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // iconButton1__duyetdon
            // 
            this.iconButton1__duyetdon.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton1__duyetdon.IconColor = System.Drawing.Color.Black;
            this.iconButton1__duyetdon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1__duyetdon.Location = new System.Drawing.Point(20, 109);
            this.iconButton1__duyetdon.Name = "iconButton1__duyetdon";
            this.iconButton1__duyetdon.Size = new System.Drawing.Size(201, 56);
            this.iconButton1__duyetdon.TabIndex = 0;
            this.iconButton1__duyetdon.Text = "Duyệt Đơn";
            this.iconButton1__duyetdon.UseVisualStyleBackColor = true;
            this.iconButton1__duyetdon.Click += new System.EventHandler(this.iconButton1__duyetdon_Click);
            // 
            // iconButton2_tuchoi
            // 
            this.iconButton2_tuchoi.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton2_tuchoi.IconColor = System.Drawing.Color.Black;
            this.iconButton2_tuchoi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton2_tuchoi.Location = new System.Drawing.Point(20, 181);
            this.iconButton2_tuchoi.Name = "iconButton2_tuchoi";
            this.iconButton2_tuchoi.Size = new System.Drawing.Size(201, 56);
            this.iconButton2_tuchoi.TabIndex = 1;
            this.iconButton2_tuchoi.Text = "Từ Chối";
            this.iconButton2_tuchoi.UseVisualStyleBackColor = true;
            this.iconButton2_tuchoi.Click += new System.EventHandler(this.iconButton2_tuchoi_Click);
            // 
            // iconButton3_thoat
            // 
            this.iconButton3_thoat.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton3_thoat.IconColor = System.Drawing.Color.Black;
            this.iconButton3_thoat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton3_thoat.Location = new System.Drawing.Point(19, 249);
            this.iconButton3_thoat.Name = "iconButton3_thoat";
            this.iconButton3_thoat.Size = new System.Drawing.Size(201, 56);
            this.iconButton3_thoat.TabIndex = 2;
            this.iconButton3_thoat.Text = "Thoát";
            this.iconButton3_thoat.UseVisualStyleBackColor = true;
            this.iconButton3_thoat.Click += new System.EventHandler(this.iconButton3_thoat_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(272, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Đơn Xin Nghỉ";
            // 
            // iconButton4_loadlaidon
            // 
            this.iconButton4_loadlaidon.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton4_loadlaidon.IconColor = System.Drawing.Color.Black;
            this.iconButton4_loadlaidon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton4_loadlaidon.Location = new System.Drawing.Point(20, 34);
            this.iconButton4_loadlaidon.Name = "iconButton4_loadlaidon";
            this.iconButton4_loadlaidon.Size = new System.Drawing.Size(201, 56);
            this.iconButton4_loadlaidon.TabIndex = 3;
            this.iconButton4_loadlaidon.Text = "Load Lại Đơn";
            this.iconButton4_loadlaidon.UseVisualStyleBackColor = true;
            this.iconButton4_loadlaidon.Click += new System.EventHandler(this.iconButton4_loadlaidon_Click);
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
            this.iconButton4.Location = new System.Drawing.Point(736, 9);
            this.iconButton4.Name = "iconButton4";
            this.iconButton4.Size = new System.Drawing.Size(34, 30);
            this.iconButton4.TabIndex = 6;
            this.iconButton4.UseVisualStyleBackColor = false;
            this.iconButton4.Click += new System.EventHandler(this.iconButton4_Click);
            // 
            // DonXinNghi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DonXinNghi";
            this.Text = "DonXinNghi";
            this.Load += new System.EventHandler(this.DonXinNghi_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DonXinNghi_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DonXinNghi_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DonXinNghi_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private FontAwesome.Sharp.IconButton iconButton3_thoat;
        private FontAwesome.Sharp.IconButton iconButton2_tuchoi;
        private FontAwesome.Sharp.IconButton iconButton1__duyetdon;
        private FontAwesome.Sharp.IconButton iconButton4_loadlaidon;
        private FontAwesome.Sharp.IconButton iconButton4;
    }
}