namespace Minimum_Cost_to_Divide_Array_Into_Subarrays
{
    public class Solution
    {
        public long MinimumCost(int[] nums, int[] cost, int k)
        {
            int n = nums.Length;
            long[] s = new long[n + 1];
            long[] c = new long[n + 1];
            for (int i = 0; i < n; ++i)
            {
                s[i + 1] = s[i] + nums[i];
                c[i + 1] = c[i] + cost[i];
            }

            long[] f = new long[n + 1];
            Array.Fill(f, long.MaxValue);
            f[0] = 0;
            for (int i = 1; i <= n; ++i)
            {
                for (int j = 0; j < i; ++j)
                {
                    long val =
                        f[j] + s[i] * (c[i] - c[j]) + (long)k * (c[n] - c[j]);
                    f[i] = Math.Min(f[i], val);
                }
            }
            return f[n];
        }
    }
}
