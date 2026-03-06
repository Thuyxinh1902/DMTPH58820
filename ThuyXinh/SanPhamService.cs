using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThuyXinh
{
    public class SanPhamService
    {
        private List<SanPham> _sanPhams = new List<SanPham>();

        public void AddSanPham(SanPham sanPham)
        {
            //Check ma da ton tai
            if (_sanPhams.Any(s => s.Ma == sanPham.Ma))
            {
                throw new Exception("Sản phẩm đã tồn tại.");
            }

            _sanPhams.Add(sanPham);
        }

        public SanPhamService()
        {
            _sanPhams.Add(new SanPham { Ma = "SP001", Ten = "Laptop Dell", NamBaoHanh = 24, Gia = 1500.0f, SoLuong = 10, DanhMuc = "Điện tử" });
            _sanPhams.Add(new SanPham { Ma = "SP002", Ten = "Điện thoại Samsung", NamBaoHanh = 12, Gia = 800.0f, SoLuong = 20, DanhMuc = "Điện tử" });
            _sanPhams.Add(new SanPham { Ma = "SP003", Ten = "Tivi LG", NamBaoHanh = 36, Gia = 2000.0f, SoLuong = 5, DanhMuc = "Điện tử" });
        }

        public bool XoaSanPham(string ma)
        {
            var sanPham = _sanPhams.FirstOrDefault(sp => sp.Ma == ma);
            if (sanPham != null)
            {
                _sanPhams.Remove(sanPham);
                return true;
            }
            return false;
        }

        public List<SanPham> GetAll()
        {
            return _sanPhams;
        }
    }
}
