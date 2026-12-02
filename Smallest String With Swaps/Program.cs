namespace Smallest_String_With_Swaps
{
    public class Solution
    {
        private int[] _parent;

        private int Find(int x)
        {
            if (_parent[x] == x) return x;
            return _parent[x] = Find(_parent[x]);
        }

        private void Unite(int a, int b)
        {
            int ra = Find(a);
            int rb = Find(b);
            if (ra != rb) _parent[ra] = rb;
        }

        public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
        {
            int n = s.Length;
            _parent = new int[n];
            for (int i = 0; i < n; i++) _parent[i] = i;

            foreach (var p in pairs)
            {
                Unite(p[0], p[1]);
            }

            var groups = new Dictionary<int, List<int>>();
            for (int i = 0; i < n; i++)
            {
                int root = Find(i);
                if (!groups.TryGetValue(root, out var list))
                {
                    list = new List<int>();
                    groups[root] = list;
                }
                list.Add(i);
            }

            char[] res = s.ToCharArray();
            foreach (var idxs in groups.Values)
            {
                int[] charCount = new int[26];
                foreach (int idx in idxs)
                {
                    charCount[s[idx] - 'a']++;
                }
                idxs.Sort();
                int charIdx = 0;
                for (int c = 0; c < 26; c++)
                {
                    char ch = (char)('a' + c);
                    while (charCount[c] > 0)
                    {
                        res[idxs[charIdx++]] = ch;
                        charCount[c]--;
                    }
                }
            }

            return new string(res);
        }
    }
}
