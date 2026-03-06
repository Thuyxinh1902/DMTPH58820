using ThuyXinh;

namespace DMTPH58820;

public class SanPhamTest
{
    private SanPhamService _service;
    [SetUp]
    public void Setup()
    {
        _service = new SanPhamService();
    }

    [Test]
    //Xóa thành công
    public void XoaThanhCong()
    {
        var result = _service.XoaSanPham("SP001");

        Assert.IsTrue(result);
    }

    [Test]
    //Xóa thành công
    public void XoaSanPham_MaTonTai2()
    {
        var result = _service.XoaSanPham("SP002");
        Assert.IsTrue(result);
    }

    [Test]
    //Xóa thất bại, mã sản phẩm không tồn tại
    public void XoaThatBai()
    {
        var result = _service.XoaSanPham("SP999");
        Assert.IsFalse(result);
    }

    [Test]
    //Xóa thất bại, mã sản phẩm không tồn tại
    public void XoaSanPham_MaKhongTonTai()
    {
        var result = _service.XoaSanPham("SP123");
        Assert.IsFalse(result);
    }

    [Test]
    //Xóa thất bại, mã rỗng
    public void XoaSanPham_MaRong()
    {
        var result = _service.XoaSanPham("");
        Assert.IsFalse(result);
    }
}

