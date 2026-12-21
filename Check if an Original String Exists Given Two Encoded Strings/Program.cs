namespace Check_if_an_Original_String_Exists_Given_Two_Encoded_Strings
{
    public class Solution
    {
        private int[,,,] f;

        public bool PossiblyEquals(string s1, string s2)
        {
            int m = s1.Length, n = s2.Length;
            f = new int[m + 1, n + 1, 2, 1000];
            for (int i = 0; i <= m; i++)
            {
                for (int j = 0; j <= n; j++)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        for (int l = 0; l < 1000; l++)
                        {
                            f[i, j, k, l] = -1;
                        }
                    }
                }
            }
            return Dfs(0, 0, 0, 0, s1, s2);
        }

        private bool Dfs(int i, int j, int which, int rest, string s1, string s2)
        {
            int m = s1.Length, n = s2.Length;

            if (f[i, j, which, rest] != -1)
            {
                return f[i, j, which, rest] == 1;
            }

            bool result = false;

            if (which == 0)
            {
                if (j == n)
                {
                    result = (i == m && rest == 0);
                }
                else if (char.IsLetter(s2[j]))
                {
                    if (rest == 0 && i != m && char.IsLetter(s1[i]))
                    {
                        result = (s1[i] == s2[j] ? Dfs(i + 1, j + 1, 0, 0, s1, s2)
                                                 : false);
                    }
                    else
                    {
                        result = (rest >= 1 ? Dfs(i, j + 1, 0, rest - 1, s1, s2)
                                            : Dfs(i, j + 1, 1, 1, s1, s2));
                    }
                }
                else
                {
                    int x = 0, k = j;
                    while (k < n && char.IsDigit(s2[k]))
                    {
                        x = x * 10 + (s2[k] - '0');
                        if ((rest >= x && Dfs(i, k + 1, 0, rest - x, s1, s2)) ||
                            (rest < x && Dfs(i, k + 1, 1, x - rest, s1, s2)))
                        {
                            result = true;
                            break;
                        }
                        k++;
                    }
                }
            }
            else
            {
                if (i == m)
                {
                    result = (j == n && rest == 0);
                }
                else if (char.IsLetter(s1[i]))
                {
                    if (rest == 0 && j != n && char.IsLetter(s2[j]))
                    {
                        result = (s1[i] == s2[j] ? Dfs(i + 1, j + 1, 0, 0, s1, s2)
                                                 : false);
                    }
                    else
                    {
                        result = (rest >= 1 ? Dfs(i + 1, j, 1, rest - 1, s1, s2)
                                            : Dfs(i + 1, j, 0, 1, s1, s2));
                    }
                }
                else
                {
                    int x = 0, k = i;
                    while (k < m && char.IsDigit(s1[k]))
                    {
                        x = x * 10 + (s1[k] - '0');
                        if ((rest >= x && Dfs(k + 1, j, 1, rest - x, s1, s2)) ||
                            (rest < x && Dfs(k + 1, j, 0, x - rest, s1, s2)))
                        {
                            result = true;
                            break;
                        }
                        k++;
                    }
                }
            }

            f[i, j, which, rest] = result ? 1 : 0;
            return result;
        }
    }
}
