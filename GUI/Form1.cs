using BUS.Services;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class Form1 : Form
    {
        private readonly NHANVIENServices _nhanVienService;
        private readonly CONGTYServices _congTyService;

        public Form1()
        {
            InitializeComponent();
            _nhanVienService = new NHANVIENServices();
            _congTyService = new CONGTYServices();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetForm();
            LoadCompanies();
            LoadAllNhanVien();
        }

        // Tải danh sách công ty vào ComboBox
        private void LoadCompanies()
        {
            var companies = _congTyService.GetAll();
            cmbCongTy.DataSource = companies;
            cmbCongTy.DisplayMember = "TenCty";
            cmbCongTy.ValueMember = "MaCty";
        }

        // Tải danh sách nhân viên vào DataGridView
        private void LoadNhanVienToGrid(List<NHANVIEN> listNhanVien)
        {
            dgvNhanVien.Rows.Clear();
            foreach (var nv in listNhanVien)
            {
                int rowIndex = dgvNhanVien.Rows.Add();
                dgvNhanVien.Rows[rowIndex].Cells[colCMND.Index].Value = nv.ID;
                dgvNhanVien.Rows[rowIndex].Cells[colHoTen.Index].Value = nv.HoTen;
                dgvNhanVien.Rows[rowIndex].Cells[colSoLanXN.Index].Value = nv.SoLanXN;
                dgvNhanVien.Rows[rowIndex].Cells[colKetQua.Index].Value = nv.AmTinh ? "Âm Tính" : "+";
            }
        }

        // Tải tất cả nhân viên
        private void LoadAllNhanVien()
        {
            var allNhanVien = _nhanVienService.GetAll();
            LoadNhanVienToGrid(allNhanVien);
        }

        // Reset form về trạng thái ban đầu
        private void ResetForm()
        {
            gbThongTinXetNghiem.Enabled = false;
            txtCCCD.Clear();
            txtHoTen.Clear();
            txtSLXN.Text = "1";
            rbAmTinh.Checked = true;
            if (cmbCongTy.Items.Count > 0)
            {
                cmbCongTy.SelectedIndex = 0;
            }
        }

        // Xử lý sự kiện click nút Tìm
        private void btnTim_Click(object sender, EventArgs e)
        {
            string id = txtCCCD.Text.Trim();

            // Validation
            if (id.Length != 9 && id.Length != 12)
            {
                MessageBox.Show("Vui lòng nhập CCCD hoặc CMND.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(id, @"^[0-9]+$"))
            {
                MessageBox.Show("ID chỉ là các kí tự số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var nhanVien = _nhanVienService.GetById(id);
            gbThongTinXetNghiem.Enabled = true;

            if (nhanVien == null) // Nhân viên mới
            {
                txtHoTen.Clear();
                txtSLXN.Text = "1";
                txtSLXN.ReadOnly = true;
                rbAmTinh.Checked = true;
                if (cmbCongTy.Items.Count > 0) cmbCongTy.SelectedIndex = 0;
            }
            else // Nhân viên đã tồn tại
            {
                txtHoTen.Text = nhanVien.HoTen;
                txtSLXN.Text = (nhanVien.SoLanXN + 1).ToString();
                txtSLXN.ReadOnly = false;
                if (nhanVien.AmTinh)
                {
                    rbAmTinh.Checked = true;
                }
                else
                {
                    rbDuongTinh.Checked = true;
                }
                cmbCongTy.SelectedValue = nhanVien.MaCty;

                // Highlight the row in DataGridView
                foreach (DataGridViewRow row in dgvNhanVien.Rows)
                {
                    if (row.Cells[colCMND.Index].Value.ToString() == id)
                    {
                        row.Selected = true;
                        dgvNhanVien.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }

        // Xử lý sự kiện click nút Cập nhật
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string id = txtCCCD.Text.Trim();
            var nhanVien = _nhanVienService.GetById(id);

            var nvData = new NHANVIEN
            {
                ID = id,
                HoTen = txtHoTen.Text,
                SoLanXN = int.Parse(txtSLXN.Text),
                AmTinh = rbAmTinh.Checked,
                MaCty = cmbCongTy.SelectedValue.ToString()
            };

            if (nhanVien == null) // Thêm mới
            {
                _nhanVienService.Add(nvData);
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else // Cập nhật
            {
                _nhanVienService.Update(nvData);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadAllNhanVien();
            ResetForm();
        }

        // Menu: Danh sách NV dương tính
        private void danhSáchNVPositiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var positiveList = _nhanVienService.GetPositiveEmployees();
            LoadNhanVienToGrid(positiveList);
        }

        // Menu: Danh sách công ty đã test đủ
        private void danhSáchCtyĐãTestTheoYCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var companies = _congTyService.GetCompaniesThatMetTestRequirement();
            if (companies.Any())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Các Công Ty đã test đủ Y/C:");
                for (int i = 0; i < companies.Count; i++)
                {
                    sb.AppendLine($"{i + 1}. {companies[i].TenCty}");
                }
                MessageBox.Show(sb.ToString(), "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không có công ty nào đã test đủ Y/C.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Menu: Xuất báo cáo
        private void xuấtBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBaoCao formBaoCao = new FormBaoCao();
            formBaoCao.ShowDialog();
        }
    }
}
