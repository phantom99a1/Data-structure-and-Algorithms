namespace Find_All_Groups_of_Farmland
{
    public class Solution
    {
        public int[][] FindFarmland(int[][] land)
        {
            int m = land.Length;
            int n = land[0].Length;
            List<int[]> farms = new List<int[]>();

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (land[i][j] == 1)
                        farms.Add(FindFarm(land, i, j, m, n));
                }
            }
            return farms.ToArray(); // check
        }

        static int[] FindFarm(int[][] land, int i, int j, int m, int n)
        {
            int r = i;
            int c = j;
            while (r + 1 < m && land[r + 1][j] == 1)
                r++;
            while (c + 1 < n && land[i][c + 1] == 1)
                c++;

            //marking other land in place as visited
            for (int x = i; x <= r; x++)
            {
                for (int y = j; y <= c; y++)
                {
                    land[x][y] = 0;
                }
            }

            return [i, j, r, c];

        }
    }
}
