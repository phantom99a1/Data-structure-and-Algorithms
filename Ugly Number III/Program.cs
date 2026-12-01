namespace Ugly_Number_III
{
    public class Solution
    {
        public int NthUglyNumber(int n, int a, int b, int c)
        {
            // Compute Least Common Multiple for each pair ab, ac, bc and abc
            long ab = Lcm(a, b);
            long ac = Lcm(a, c);
            long bc = Lcm(b, c);
            long abc = Lcm(ab, c);

            // Define bourdaries for Binary Search
            long l = 1;
            long r = Math.Min(a, Math.Min(b, c)) * n;    // Since if we take the min number and multiple it n times, we will get at least n ugly numbers

            while (l < r)
            {
                long mid = l + (r - l) / 2;

                /* Formula: count(X) = X/a + X/b + X/c
                                - X/lcm(a,b) - X/lcm(a,c) - X/lcm(b,c)
                                + X/lcm(a,b,c) */
                long count = mid / a + mid / b + mid / c - mid / ab - mid / ac - mid / bc + mid / abc;
                if (count < n)
                    l = mid + 1;
                else
                    r = mid;
            }
            return (int)l;
        }

        private long Gcd(long x, long y)
        {
            while (y != 0)
            {
                long temp = x % y;
                x = y;
                y = temp;
            }
            return x;
        }

        private long Lcm(long x, long y)
        {
            return x / Gcd(x, y) * y;
        }
    }
}
