using ThuyXinh;
namespace DMTPH58820
{
    [TestFixture]
    public class Tests
    {
        private Service _service;

        [SetUp]
        public void Setup()
        {
            _service = new Service();
        }

        [Test]
        //Sử dụng kỹ thuật phân vùng tương đương, n < 1 ( ngoài khoảng hợp lệ)
        public void nBang0()
        {
            Assert.Throws<ArgumentException>(() => _service.TongSoLe(0));
        }

        [Test]
        //Sử dụng kỹ thuật biên, n = 1 ( biên dưới )
        public void nBang1()
        {
            int result = _service.TongSoLe(1);
            Assert.AreEqual(1, result);
        }

        [Test]
        //Sử dụng kỹ thuật biên, n = 2 ( cận biên dưới )
        public void nBang2()
        {
            int result = _service.TongSoLe(2);
            Assert.AreEqual(1, result);
        }

        [Test]
        //Sử dụng kỹ thuật phân vùng tương đương, n >= 1 ( trong khoảng hợp lệ)
        public void nBang5()
        {
            int result = _service.TongSoLe(5);
            Assert.AreEqual(9, result);
        }

        [Test]
        //Sử dụng kỹ thuật phân vùng tương đương, n >= 1 ( trong khoảng hợp lệ)
        public void nBang6()
        {
            int result = _service.TongSoLe(6);
            Assert.AreEqual(9, result);
        }
    }
}
