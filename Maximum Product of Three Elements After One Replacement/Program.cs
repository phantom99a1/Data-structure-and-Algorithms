namespace Maximum_Product_of_Three_Elements_After_One_Replacement
{
    public class Solution
    {
        public long MaxProduct(int[] nums)
        {
            int maxi1 = int.MinValue, maxi2 = int.MinValue;     // Largest and second largest absolute values
            foreach (int value in nums)
            {
                int it = Math.Abs(value);       // Only the magnitude matters
                if (it > maxi1)
                {
                    maxi2 = maxi1;              // Old largest becomes second largest
                    maxi1 = it;
                }
                else if (it > maxi2)
                {
                    maxi2 = it;
                }
            }
            return (long)maxi1 * 100000L * maxi2;  // 64-bit multiplication avoids overflow
        }
    }
}
