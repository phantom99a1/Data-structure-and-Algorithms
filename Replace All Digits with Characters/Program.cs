namespace Replace_All_Digits_with_Characters
{
    public class Solution
    {
        public string ReplaceDigits(string s)
        {
            int i = 0;
            char[] chars = s.ToCharArray();
            while (i < chars.Length)
            {
                var x = (chars[i] - '0');
                if (x >= 0 && x <= 9)
                {
                    chars[i] = (char)(chars[i - 1] + x);
                }
                i++;
            }
            return new string(chars);
        }
    }
}
