namespace GUI
{
    partial class FormBaoCao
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbCongTyBaoCao = new System.Windows.Forms.ComboBox();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTenCongTy = new System.Windows.Forms.Label();
            this.colBaoCaoCCCD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaoCaoHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaoCaoKetQua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Công Ty";
            // 
            // cmbCongTyBaoCao
            // 
            this.cmbCongTyBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCongTyBaoCao.FormattingEnabled = true;
            this.cmbCongTyBaoCao.Location = new System.Drawing.Point(99, 24);
            this.cmbCongTyBaoCao.Name = "cmbCongTyBaoCao";
            this.cmbCongTyBaoCao.Size = new System.Drawing.Size(334, 24);
            this.cmbCongTyBaoCao.TabIndex = 1;
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.Location = new System.Drawing.Point(458, 20);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(89, 32);
            this.btnXemBaoCao.TabIndex = 2;
            this.btnXemBaoCao.Text = "Xem";
            this.btnXemBaoCao.UseVisualStyleBackColor = true;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AllowUserToDeleteRows = false;
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoCao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBaoCaoCCCD,
            this.colBaoCaoHoTen,
            this.colBaoCaoKetQua});
            this.dgvBaoCao.Location = new System.Drawing.Point(27, 186);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.RowHeadersWidth = 51;
            this.dgvBaoCao.RowTemplate.Height = 24;
            this.dgvBaoCao.Size = new System.Drawing.Size(741, 305);
            this.dgvBaoCao.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(308, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Khu công nghiệp VSIP 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(234, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(325, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "8 Hữu Nghị, Bình Hoà, Thuận An, Bình Dương";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(245, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(302, 25);
            this.label4.TabIndex = 6;
            this.label4.Text = "PHIẾU KẾT QUẢ XÉT NGHIỆM";
            // 
            // lblTenCongTy
            // 
            this.lblTenCongTy.AutoSize = true;
            this.lblTenCongTy.Location = new System.Drawing.Point(24, 167);
            this.lblTenCongTy.Name = "lblTenCongTy";
            this.lblTenCongTy.Size = new System.Drawing.Size(59, 16);
            this.lblTenCongTy.TabIndex = 7;
            this.lblTenCongTy.Text = "Công ty: ";
            // 
            // colBaoCaoCCCD
            // 
            this.colBaoCaoCCCD.HeaderText = "CCCD/CMND";
            this.colBaoCaoCCCD.MinimumWidth = 6;
            this.colBaoCaoCCCD.Name = "colBaoCaoCCCD";
            this.colBaoCaoCCCD.ReadOnly = true;
            // 
            // colBaoCaoHoTen
            // 
            this.colBaoCaoHoTen.HeaderText = "Họ Và Tên";
            this.colBaoCaoHoTen.MinimumWidth = 6;
            this.colBaoCaoHoTen.Name = "colBaoCaoHoTen";
            this.colBaoCaoHoTen.ReadOnly = true;
            // 
            // colBaoCaoKetQua
            // 
            this.colBaoCaoKetQua.HeaderText = "Kết Quả";
            this.colBaoCaoKetQua.MinimumWidth = 6;
            this.colBaoCaoKetQua.Name = "colBaoCaoKetQua";
            this.colBaoCaoKetQua.ReadOnly = true;
            // 
            // FormBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 513);
            this.Controls.Add(this.lblTenCongTy);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvBaoCao);
            this.Controls.Add(this.btnXemBaoCao);
            this.Controls.Add(this.cmbCongTyBaoCao);
            this.Controls.Add(this.label1);
            this.Name = "FormBaoCao";
            this.Text = "Báo cáo xét nghiệm";
            this.Load += new System.EventHandler(this.FormBaoCao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCongTyBaoCao;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTenCongTy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaoCaoCCCD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaoCaoHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaoCaoKetQua;
    }
}
