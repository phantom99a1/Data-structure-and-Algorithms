namespace Apply_Discount_Every_n_Orders
{
    public class Cashier
    {
        private readonly int _n;
        private readonly int _discount;
        private int _count = 0;
        private readonly int[] _priceMap = new int[201];

        public Cashier(int n, int discount, int[] products, int[] prices)
        {
            _n = n;
            _discount = discount;
            for (int i = 0; i < products.Length; i++)
            {
                _priceMap[products[i]] = prices[i];
            }
        }

        public double GetBill(int[] product, int[] amount)
        {
            _count++;
            double total = 0.0;
            for (int i = 0; i < product.Length; i++)
            {
                total += _priceMap[product[i]] * amount[i];
            }
            if (_count % _n == 0)
            {
                total *= (100.0 - _discount) / 100.0;
            }
            return total;
        }
    }
}
