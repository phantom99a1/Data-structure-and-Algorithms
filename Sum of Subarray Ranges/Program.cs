namespace Sum_of_Subarray_Ranges
{
    public class Solution
    {
        public long SubArrayRanges(int[] nums)
        {
            int n = nums.Length;
            long result = 0;

            Stack<int> stack = new Stack<int>();

            // Find previous smaller element's distance
            int[] prevSmaller = new int[n];
            stack.Clear();
            for (int i = 0; i < n; i++)
            {
                while (stack.Count > 0 && nums[stack.Peek()] > nums[i])
                {
                    stack.Pop();
                }
                prevSmaller[i] = stack.Count > 0 ? i - stack.Peek() : i + 1;
                stack.Push(i);
            }

            // Find next smaller element's distance
            int[] nextSmaller = new int[n];
            stack.Clear();
            for (int i = n - 1; i >= 0; i--)
            {
                while (stack.Count > 0 && nums[stack.Peek()] >= nums[i])
                {
                    stack.Pop();
                }
                nextSmaller[i] = stack.Count > 0 ? stack.Peek() - i : n - i;
                stack.Push(i);
            }

            // Find previous greater element's distance
            int[] prevGreater = new int[n];
            stack.Clear();
            for (int i = 0; i < n; i++)
            {
                while (stack.Count > 0 && nums[stack.Peek()] < nums[i])
                {
                    stack.Pop();
                }
                prevGreater[i] = stack.Count > 0 ? i - stack.Peek() : i + 1;
                stack.Push(i);
            }

            // Find next greater element's distance
            int[] nextGreater = new int[n];
            stack.Clear();
            for (int i = n - 1; i >= 0; i--)
            {
                while (stack.Count > 0 && nums[stack.Peek()] <= nums[i])
                {
                    stack.Pop();
                }
                nextGreater[i] = stack.Count > 0 ? stack.Peek() - i : n - i;
                stack.Push(i);
            }

            // Calculate final result
            long minSum = 0;
            long maxSum = 0;
            for (int i = 0; i < n; i++)
            {
                minSum += (long)nums[i] * prevSmaller[i] * nextSmaller[i];
                maxSum += (long)nums[i] * prevGreater[i] * nextGreater[i];
            }

            return maxSum - minSum;
        }
    }
}
