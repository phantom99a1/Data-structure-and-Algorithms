namespace Minimum_Deletions_for_At_Most_K_Distinct_Characters
{
    public class Solution
    {
        public int MinDeletion(string s, int k)
        {
            int[] cnt = new int[26];
            foreach (char c in s)
            {
                cnt[c - 'a']++;
            }
            Array.Sort(cnt);
            return cnt.Take(26 - k).Sum();
        }
    }
}
