using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace BUS.Services
{
    public class NHANVIENServices
    {
        private readonly QLXetNghiemDBContext _context;

        public NHANVIENServices()
        {
            _context = new QLXetNghiemDBContext();
        }

        // Lấy tất cả nhân viên
        public List<NHANVIEN> GetAll()
        {
            return _context.NHANVIENs.Include(nv => nv.CONGTY).ToList();
        }

        // Tìm nhân viên theo ID (CCCD/CMND)
        public NHANVIEN GetById(string id)
        {
            return _context.NHANVIENs.FirstOrDefault(nv => nv.ID == id);
        }

        // Thêm nhân viên mới
        public void Add(NHANVIEN nv)
        {
            if (GetById(nv.ID) == null)
            {
                _context.NHANVIENs.Add(nv);
                _context.SaveChanges();
            }
        }

        // Cập nhật thông tin nhân viên
        public void Update(NHANVIEN nv)
        {
            var existingNv = _context.NHANVIENs.Find(nv.ID);
            if (existingNv != null)
            {
                existingNv.HoTen = nv.HoTen;
                existingNv.SoLanXN = nv.SoLanXN;
                existingNv.AmTinh = nv.AmTinh;
                existingNv.MaCty = nv.MaCty;
                _context.SaveChanges();
            }
        }

        // Lấy danh sách nhân viên dương tính
        public List<NHANVIEN> GetPositiveEmployees()
        {
            return _context.NHANVIENs.Where(nv => !nv.AmTinh).Include(nv => nv.CONGTY).ToList();
        }

        // Lấy danh sách nhân viên theo công ty
        public List<NHANVIEN> GetByCompany(string maCty)
        {
            return _context.NHANVIENs.Where(nv => nv.MaCty == maCty).ToList();
        }
    }
}