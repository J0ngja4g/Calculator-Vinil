namespace โปรแกรมคำนวณภาษีป้าย
{
    partial class Form1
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtkwang = new System.Windows.Forms.TextBox();
            this.txtyao = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbtype = new System.Windows.Forms.ComboBox();
            this.process = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.lbljumnuan = new System.Windows.Forms.Label();
            this.txtjumnuan = new System.Windows.Forms.TextBox();
            this.cmbjumnuan = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::โปรแกรมคำนวณภาษีป้าย.Properties.Resources.Screenshot_2023_09_14_194441;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(372, 661);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("TH SarabunPSK", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(533, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(316, 57);
            this.label1.TabIndex = 1;
            this.label1.Text = "โปรแกรมคำนวณภาษีป้าย";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(436, 220);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 40);
            this.label2.TabIndex = 2;
            this.label2.Text = "ขนาดป้าย";
            // 
            // txtkwang
            // 
            this.txtkwang.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtkwang.Location = new System.Drawing.Point(537, 213);
            this.txtkwang.Name = "txtkwang";
            this.txtkwang.Size = new System.Drawing.Size(121, 47);
            this.txtkwang.TabIndex = 3;
            // 
            // txtyao
            // 
            this.txtyao.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtyao.Location = new System.Drawing.Point(704, 213);
            this.txtyao.Name = "txtyao";
            this.txtyao.Size = new System.Drawing.Size(121, 47);
            this.txtyao.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(668, 216);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 40);
            this.label3.TabIndex = 5;
            this.label3.Text = "X";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(831, 220);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 40);
            this.label4.TabIndex = 6;
            this.label4.Text = "เซนติเมตร";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(436, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 40);
            this.label5.TabIndex = 7;
            this.label5.Text = "ประเภทป้าย";
            // 
            // cmbtype
            // 
            this.cmbtype.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbtype.FormattingEnabled = true;
            this.cmbtype.Items.AddRange(new object[] {
            "ประเภทที่ 1",
            "ประเภทที่ 2",
            "ประเภทที่ 3 ข้อ ก",
            "ประเภทที่ 3 ข้อ ข ",
            "ประเภทที่ 4 ข้อ ก",
            "ประเภทที่ 4 ข้อ ข",
            "ประเภทที่ 4 ข้อ ค",
            "ประเภทที่ 4 ข้อ ง"});
            this.cmbtype.Location = new System.Drawing.Point(561, 116);
            this.cmbtype.Name = "cmbtype";
            this.cmbtype.Size = new System.Drawing.Size(288, 48);
            this.cmbtype.TabIndex = 8;
            // 
            // process
            // 
            this.process.Font = new System.Drawing.Font("TH SarabunPSK", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.process.Location = new System.Drawing.Point(1022, 293);
            this.process.Name = "process";
            this.process.Size = new System.Drawing.Size(265, 95);
            this.process.TabIndex = 9;
            this.process.Text = "คำนวณ";
            this.process.UseVisualStyleBackColor = true;
            this.process.Click += new System.EventHandler(this.process_Click);
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("TH SarabunPSK", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(1022, 185);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(265, 95);
            this.reset.TabIndex = 10;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // lbljumnuan
            // 
            this.lbljumnuan.AutoSize = true;
            this.lbljumnuan.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbljumnuan.Location = new System.Drawing.Point(476, 406);
            this.lbljumnuan.Name = "lbljumnuan";
            this.lbljumnuan.Size = new System.Drawing.Size(152, 40);
            this.lbljumnuan.TabIndex = 11;
            this.lbljumnuan.Text = "กรอกจำนวนป้าย";
            // 
            // txtjumnuan
            // 
            this.txtjumnuan.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtjumnuan.Location = new System.Drawing.Point(634, 399);
            this.txtjumnuan.Name = "txtjumnuan";
            this.txtjumnuan.Size = new System.Drawing.Size(161, 47);
            this.txtjumnuan.TabIndex = 12;
            this.txtjumnuan.TextChanged += new System.EventHandler(this.txtjumnuan_TextChanged);
            // 
            // cmbjumnuan
            // 
            this.cmbjumnuan.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbjumnuan.FormattingEnabled = true;
            this.cmbjumnuan.Items.AddRange(new object[] {
            "คำนวณ 1 ป้าย",
            "คำนวณมากกว่า 1 ป้าย"});
            this.cmbjumnuan.Location = new System.Drawing.Point(561, 312);
            this.cmbjumnuan.Name = "cmbjumnuan";
            this.cmbjumnuan.Size = new System.Drawing.Size(288, 48);
            this.cmbjumnuan.TabIndex = 14;
            this.cmbjumnuan.SelectedIndexChanged += new System.EventHandler(this.cmbjumnuan_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("TH SarabunPSK", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(436, 320);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 40);
            this.label6.TabIndex = 13;
            this.label6.Text = "จำนวนป้าย";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1419, 685);
            this.Controls.Add(this.cmbjumnuan);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtjumnuan);
            this.Controls.Add(this.lbljumnuan);
            this.Controls.Add(this.reset);
            this.Controls.Add(this.process);
            this.Controls.Add(this.cmbtype);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtyao);
            this.Controls.Add(this.txtkwang);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "โปรแกรมคำนวณภาษีป้าย";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtkwang;
        private System.Windows.Forms.TextBox txtyao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbtype;
        private System.Windows.Forms.Button process;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Label lbljumnuan;
        private System.Windows.Forms.TextBox txtjumnuan;
        private System.Windows.Forms.ComboBox cmbjumnuan;
        private System.Windows.Forms.Label label6;
    }
}

