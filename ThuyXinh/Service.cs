namespace ThuyXinh
{
    public class Service
    {

        public int TongSoLe(int n)
        {
            if (n < 1)
                throw new ArgumentException("n phải >= 1");

            int sum = 0;

            for (int i = 1; i <= n; i += 2)
            {
                sum += i;
            }

            return sum;
        }

    }
}
