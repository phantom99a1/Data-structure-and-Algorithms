namespace Kth_Distinct_String_in_an_Array
{
    public class Solution
    {
        public string KthDistinct(string[] arr, int k)
        {
            Dictionary<string, int> f = new();

            foreach (string s in arr)
            {
                if (f.ContainsKey(s))
                {
                    f[s]++;
                }
                else
                {
                    f[s] = 1;
                }
            }

            int count = 0;
            foreach (var x in f)
            {
                if (x.Value == 1)
                {
                    count++;
                    if (count == k)
                    {
                        return x.Key;
                    }
                }
            }

            return "";
        }
    }
}
