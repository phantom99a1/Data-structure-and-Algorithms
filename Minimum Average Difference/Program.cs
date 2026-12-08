namespace Minimum_Average_Difference
{
    public class Solution
    {
        public int MinimumAverageDifference(int[] nums)
        {
            int length = nums.Length;

            long totalSum = 0;
            foreach (int value in nums)
            {
                totalSum += value;
            }

            long prefixSum = 0;
            int minimumDifference = int.MaxValue;
            int bestIndex = 0;

            for (int index = 0; index < length; index++)
            {
                prefixSum += nums[index];

                long suffixSum = totalSum - prefixSum;
                int leftCount = index + 1;
                int rightCount = length - index - 1;

                long leftAverage = prefixSum / leftCount;
                long rightAverage = rightCount == 0 ? 0 : suffixSum / rightCount;
                int difference = (int)Math.Abs(leftAverage - rightAverage);

                if (difference < minimumDifference)
                {
                    minimumDifference = difference;
                    bestIndex = index;

                    if (minimumDifference == 0)
                    {
                        break;
                    }
                }
            }

            return bestIndex;
        }
    }
}
