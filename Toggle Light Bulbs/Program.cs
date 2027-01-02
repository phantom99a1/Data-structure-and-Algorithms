namespace Toggle_Light_Bulbs
{
    public class Solution
    {
        public IList<int> ToggleLightBulbs(IList<int> bulbs)
        {
            Dictionary<int, int> freq = new();

            foreach (int b in bulbs)
            {
                if (!freq.ContainsKey(b))
                {
                    freq[b] = 1;
                }
                else
                {
                    freq[b]++;
                }
            }

            var ans = new List<int>();

            foreach (var f in freq)
            {
                if (f.Value % 2 != 0)
                {
                    ans.Add(f.Key);
                }
            }

            ans.Sort();

            return ans;
        }
    }
}
