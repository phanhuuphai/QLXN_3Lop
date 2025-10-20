using BUS.Services;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class FormBaoCao : Form
    {
        private readonly NHANVIENServices _nhanVienService;
        private readonly CONGTYServices _congTyService;

        public FormBaoCao()
        {
            InitializeComponent();
            _nhanVienService = new NHANVIENServices();
            _congTyService = new CONGTYServices();
        }

        private void FormBaoCao_Load(object sender, EventArgs e)
        {
            LoadCompanies();
        }

        // Tải danh sách công ty vào ComboBox
        private void LoadCompanies()
        {
            var companies = _congTyService.GetAll();
            cmbCongTyBaoCao.DataSource = companies;
            cmbCongTyBaoCao.DisplayMember = "TenCty";
            cmbCongTyBaoCao.ValueMember = "MaCty";
        }

        // Xử lý sự kiện click nút Xem báo cáo
        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (cmbCongTyBaoCao.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một công ty.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maCty = cmbCongTyBaoCao.SelectedValue.ToString();
            string tenCty = ((CONGTY)cmbCongTyBaoCao.SelectedItem).TenCty;

            lblTenCongTy.Text = "Công ty: " + tenCty.ToUpper();

            var nhanVienList = _nhanVienService.GetByCompany(maCty);

            dgvBaoCao.Rows.Clear();
            foreach (var nv in nhanVienList)
            {
                int rowIndex = dgvBaoCao.Rows.Add();
                dgvBaoCao.Rows[rowIndex].Cells[colBaoCaoCCCD.Index].Value = nv.ID;
                dgvBaoCao.Rows[rowIndex].Cells[colBaoCaoHoTen.Index].Value = nv.HoTen;
                dgvBaoCao.Rows[rowIndex].Cells[colBaoCaoKetQua.Index].Value = nv.AmTinh ? "Âm Tính" : "Dương Tính";
            }
        }
    }
}
