namespace Maximum_Profit_from_Valid_Topological_Order_in_DAG
{
    using System;
    using System.Linq;

    public class Solution
    {
        public int MaxProfit(int n, int[][] edges, int[] score)
        {
            int[] pre = new int[n], succ = new int[n];
            foreach (int[] edge in edges)
            {
                int u = edge[0], v = edge[1];
                pre[v] |= 1 << u;
                succ[u] |= 1 << v;
            }

            int[] order = Enumerable.Range(0, n).OrderBy(u => score[u]).ToArray();
            for (int i = 0; i < n; i++)
            {
                int u = order[i];
                for (int j = i + 1; j < n; j++)
                {
                    int v = order[j];
                    if ((pre[u] & ~pre[v]) == 0 && (succ[v] & ~succ[u]) == 0)
                    {
                        pre[v] |= 1 << u;
                        succ[u] |= 1 << v;
                    }
                }
            }

            int[] memo = new int[1 << n];
            return Dp((1 << n) - 1, 1, pre, score, memo);
        }

        private int Dp(int mask, int position, int[] pre, int[] score, int[] memo)
        {
            // Scores are positive, so 0 means unvisited.
            if (mask == 0 || memo[mask] > 0) return memo[mask];

            int best = 0;
            for (int u = 0; u < score.Length; u++)
            {
                int bit = 1 << u;
                if ((mask & bit) == 0 || (pre[u] & mask) != 0) continue;

                int rest = Dp(mask ^ bit, position + 1, pre, score, memo);
                best = Math.Max(best, score[u] * position + rest);
            }
            return memo[mask] = best;
        }
    }
}
