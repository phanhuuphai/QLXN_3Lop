using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS.Services
{
    public class CONGTYServices
    {
        private readonly QLXetNghiemDBContext _context;

        public CONGTYServices()
        {
            _context = new QLXetNghiemDBContext();
        }

        // Lấy tất cả công ty
        public List<CONGTY> GetAll()
        {
            return _context.Set<CONGTY>().ToList();
        }

        // Lấy danh sách các công ty đã test đủ theo yêu cầu
        public List<CONGTY> GetCompaniesThatMetTestRequirement()
        {
            var companies = _context.Set<CONGTY>().ToList();
            var testedEmployees = _context.Set<NHANVIEN>().ToList();

            var result = new List<CONGTY>();

            foreach (var company in companies)
            {
                int testedCount = testedEmployees.Count(nv => nv.MaCty == company.MaCty);
                if (testedCount >= company.SLNV)
                {
                    result.Add(company);
                }
            }
            return result;
        }
    }
}