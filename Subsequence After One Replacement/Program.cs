namespace Subsequence_After_One_Replacement
{
    public class Solution
    {
        public bool CanMakeSubsequence(string s, string t)
        {
            int n = s.Length;
            if (n > t.Length)
                return false;
            int exact = 0;
            int changed = 0;
            foreach (char ch in t)
            {
                if (changed == n)
                    return true;
                if (s[changed] == ch) ++changed;
                int candidate = exact + 1;
                if (changed < candidate) changed = candidate;
                if (s[exact] == ch) ++exact;
            }
            return changed == n;
        }
    }
}
