namespace Replace_Elements_in_an_Array
{
    public class Solution
    {
        public int[] ArrayChange(int[] nums, int[][] operations)
        {
            Dictionary<int, int> mpp = new Dictionary<int, int>();

            // Store each element's index in the hash map.
            for (int i = 0; i < nums.Length; i++)
            {
                mpp[nums[i]] = i;
            }

            // Process all replacement operations.
            foreach (int[] it in operations)
            {
                int oldVal = it[0];
                int newVal = it[1];

                // Find the index of the element to be replaced.
                int idx = mpp[oldVal];

                // Update the hash map with the new element.
                mpp.Remove(oldVal);
                mpp[newVal] = idx;

                // Replace the element directly in the array.
                nums[idx] = newVal;
            }

            return nums;
        }
    }
}
